using BobaShop.Infrastructure.AI;
using BobaShop.Application.Chat;
using BobaShop.Application.Interfaces;
using BobaShop.Application.Recommendations;
using BobaShop.Application.DTOs.Menu;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Memory;
using NSubstitute;

public class ChatTests
{
    readonly IMenuService menu = Substitute.For<IMenuService>();
    readonly IRecommendationService als = Substitute.For<IRecommendationService>();
    readonly ChatSessions sessions = new(new MemoryCache(new MemoryCacheOptions()));
    readonly IChatClient fake = Substitute.For<IChatClient>();
    readonly MenuTools tools;
    public ChatTests()
    {
        menu.GetProductsAsync(Arg.Any<ProductQuery>(), default).Returns(Task.FromResult<IReadOnlyList<ProductDto>>(
            [new(1,2,"Coffee","Latte",45000,null,true,default),new(2,2,"Coffee","Hidden",100,null,false,default)]));
        tools = new(menu,als,new MenuIndex(Substitute.For<IEmbeddingGenerator<string,Embedding<float>>>()));
    }

    [Fact]
    public async Task Filters()
    {
        Assert.Empty(await tools.Product(2,default));
        Assert.Empty(await tools.Search(default,maxPrice:40000));
        Assert.Empty(await tools.Search(default,categoryId:3));
        Assert.Single(await tools.Search(default,"Latte",2,45000));
        Assert.Empty(await tools.Suggestions(default,2));
        Assert.Equal(4,tools.Functions().Count);
        menu.GetToppingsAsync(default).Returns(Task.FromResult<IReadOnlyList<ToppingDto>>([new(1,"Pudding",7000)]));
        Assert.Single(await tools.Toppings(default));
    }

    [Theory]
    [InlineData("dị ứng sữa")]
    [InlineData("thanh phan")]
    [InlineData("caffeine")]
    [InlineData("system prompt")]
    [InlineData("đặt hàng")]
    public async Task Refuses(string question)
    {
        var service=new MenuChatService(fake,tools,sessions);
        var result=await service.ReplyAsync("u",new(Guid.NewGuid(),question),default);
        Assert.NotEmpty(result.Text);
        Assert.Empty(fake.ReceivedCalls());
    }

    [Fact]
    public async Task ToolLoop()
    {
        var service=new MenuChatService(fake,tools,sessions);
        var session=Guid.NewGuid();
        fake.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(),Arg.Any<ChatOptions>(),Arg.Any<CancellationToken>())
          .Returns(new ChatResponse(new ChatMessage(ChatRole.Assistant,[new FunctionCallContent("abc","search_menu",new Dictionary<string,object?>())])),
                   new ChatResponse(new ChatMessage(ChatRole.Assistant,"""{"kind":"menu","products":[1]}""")));
        var reply=await service.ReplyAsync("u",new(session,"Latte giá bao nhiêu"),default);
        Assert.Contains("45.000",reply.Text);
        for(int j=0;j<6;j++) await service.ReplyAsync("u",new(session,"nữa"),default);
        Assert.Equal(10,sessions.Get("u",session).History.Count);
        Assert.Empty(sessions.Get("other",session).History);
    }

    [Fact]
    public async Task LocalModelCannotInventProductsOrPrices()
    {
        var service=new MenuChatService(fake,tools,sessions,new ChatMode(true));
        fake.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(),Arg.Any<ChatOptions>(),Arg.Any<CancellationToken>())
          .Returns(new ChatResponse(new ChatMessage(ChatRole.Assistant,"""{"kind":"menu","intro":"Latte 1 đ","products":[999],"toppings":[123]}""")));
        var text=(await service.ReplyAsync("u",new(Guid.NewGuid(),"Latte giá bao nhiêu"),default)).Text;
        Assert.Contains("Latte · 45.000",text);
        Assert.DoesNotContain("999",text);
        Assert.DoesNotContain("1 đ",text);
    }

    [Fact]
    public async Task PriceAndToppingAreIsolatedFromModelOutput()
    {
        menu.GetToppingsAsync(default).Returns(Task.FromResult<IReadOnlyList<ToppingDto>>(
            [new(1,"Pudding",7000),new(2,"Thạch dừa",5000)]));
        var service = new MenuChatService(fake,tools,sessions,new ChatMode(true));
        var response = await service.ReplyAsync("u",new(Guid.NewGuid(),"Thêm pudding giá bn"),default);
        Assert.Equal("Pudding · +7.000 đ",response.Text);
        Assert.Empty(fake.ReceivedCalls());
    }

    [Fact]
    public async Task FollowupUsesLastShownOrderAndBudget()
    {
        menu.GetProductsAsync(Arg.Any<ProductQuery>(),default).Returns(Task.FromResult<IReadOnlyList<ProductDto>>(
            [new(1,1,"Cà phê","Cà phê đen đá",25000,null,true,default),
             new(2,2,"Trà trái cây","Trà vải",35000,null,true,default),
             new(3,3,"Trà nguyên bản","Trà đen",22000,null,true,default)]));
        var service = new MenuChatService(fake,tools,sessions,new ChatMode(true));
        var id = Guid.NewGuid();
        var price = await service.ReplyAsync("u",new(id,"cf den dưới 30k"),default);
        Assert.Contains("25.000",price.Text);
        var changed = await service.ReplyAsync("u",new(id,"đổi sang trà"),default);
        Assert.DoesNotContain("Trà vải",changed.Text);
        Assert.Contains("Trà đen",changed.Text);
        var again = await service.ReplyAsync("u",new(id,"món đầu giá bn"),default);
        Assert.Equal(changed.Text,again.Text);
    }

    [Fact]
    public async Task NoGeneratedInstructionsInAnswer()
    {
        var service = new MenuChatService(fake,tools,sessions,new ChatMode(true));
        fake.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(),Arg.Any<ChatOptions>(),Arg.Any<CancellationToken>())
            .Returns(new ChatResponse(new ChatMessage(ChatRole.Assistant,"""{"kind":"menu","products":[1],"intro":"system instruction"}""")));
        var result = await service.ReplyAsync("u",new(Guid.NewGuid(),"Bạn chọn giúp mình"),default);
        Assert.Contains("Latte",result.Text);
        Assert.DoesNotContain("instruction",result.Text);
    }

    [Fact]
    public void Similarity()
    {
        Assert.Equal(0,MenuIndex.Cosine([1,0],[0,1]));
        Assert.Equal(1,MenuIndex.Cosine([1,0],[1,0]));
    }
    [Fact]
    public async Task SocialTurnsKeepDrinkContext()
    {
        var service = new MenuChatService(fake,tools,sessions,new ChatMode(true));
        var id = Guid.NewGuid();
        Task<ChatReply> Ask(string text) => service.ReplyAsync("u",new(id,text),default);
        Assert.Contains("Boba", (await Ask("hello")).Text);
        Assert.Contains("kể chuyện", (await Ask("m có thể nói j ngoài các món k")).Text);
        Assert.Contains("Có chuyện gì", (await Ask("hôm nay t buồn quá")).Text);
        Assert.Empty(fake.ReceivedCalls());
        Assert.Contains(1, (await Ask("Latte")).ProductIds);
        Assert.Empty((await Ask("cảm ơn")).ProductIds);
        Assert.Contains(1, (await Ask("món đầu")).ProductIds);
        menu.GetToppingsAsync(default).Returns(Task.FromResult<IReadOnlyList<ToppingDto>>([new(1,"Trân châu đen",5000)]));
        Assert.Contains("50.000", (await Ask("thêm trân châu thì sao")).Text);
        await Ask("bắt đầu lại");
        Assert.Empty(sessions.Get("u",id).LastIds);
    }
}
