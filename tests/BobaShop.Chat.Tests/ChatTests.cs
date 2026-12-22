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
        fake.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(),Arg.Any<ChatOptions>(),default)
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
        fake.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(),Arg.Any<ChatOptions>(),default)
          .Returns(new ChatResponse(new ChatMessage(ChatRole.Assistant,"""{"kind":"menu","intro":"Latte 1 đ","products":[999],"toppings":[123]}""")));
        var text=(await service.ReplyAsync("u",new(Guid.NewGuid(),"Latte giá bao nhiêu"),default)).Text;
        Assert.Contains("Latte · 45.000",text);
        Assert.DoesNotContain("999",text);
        Assert.DoesNotContain("1 đ",text);
    }

    [Fact]
    public void Similarity()
    {
        Assert.Equal(0,MenuIndex.Cosine([1,0],[0,1]));
        Assert.Equal(1,MenuIndex.Cosine([1,0],[1,0]));
    }
}
