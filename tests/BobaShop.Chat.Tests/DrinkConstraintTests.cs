using BobaShop.Application.DTOs.Menu;
using BobaShop.Application.Interfaces;
using BobaShop.Application.Recommendations;
using BobaShop.Infrastructure.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Memory;
using NSubstitute;

public class DrinkConstraintTests
{
    readonly IChatClient model = Substitute.For<IChatClient>();
    readonly Guid id = Guid.NewGuid();
    readonly MenuChatService service;

    public DrinkConstraintTests()
    {
        var menu = Substitute.For<IMenuService>();
        menu.GetProductsAsync(Arg.Any<ProductQuery>(),Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<ProductDto>>([
                new(101,11,"Trà sữa","Trà sữa sen",31000,null,true,default),
                new(102,11,"Trà sữa","Trà sữa đào",37000,null,true,default),
                new(103,11,"Trà sữa","Trà sữa gừng",49000,null,true,default),
                new(104,12,"Cà phê","Cà phê kem",33000,null,true,default),
                new(105,12,"Cà phê","Cà phê phin",41000,null,true,default),
                new(106,11,"Trà sữa","Trà sữa bí đỏ",32000,null,false,default)
            ]));
        var tools = new MenuTools(menu,Substitute.For<IRecommendationService>(),
            new MenuIndex(Substitute.For<IEmbeddingGenerator<string,Embedding<float>>>()));
        service = new(model,tools,new ChatSessions(new MemoryCache(new MemoryCacheOptions())),new ChatMode(true));
        model.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(),Arg.Any<ChatOptions>(),Arg.Any<CancellationToken>())
            .Returns(new ChatResponse(new ChatMessage(ChatRole.Assistant,"987")));
    }

    async Task<string> Ask(string text) => (await service.ReplyAsync("guest",new(id,text),default)).Text;

    [Theory]
    [InlineData("Trà sữa từ 31 tới 36 ngàn","sen")]
    [InlineData("Trà sữa trên 37.000đ","gừng")]
    [InlineData("ts tầm 36k","đào")]
    [InlineData("ts từ 37k không đào","gừng")]
    [InlineData("ly trà sữa mắc nhất","gừng")]
    [InlineData("cf rẻ nhất cho anh","kem")]
    public async Task OneEligibleDrink(string query,string name)
    {
        var text=await Ask(query);
        Assert.Contains(name,text);
        Assert.Single(text.Split('\n'),line=>line.Contains(" · "));
        Assert.Empty(model.ReceivedCalls());
    }

    [Fact]
    public async Task SwitchCategoryAndReplaceBudget()
    {
        await Ask("trà sữa dưới 34k");
        Assert.Contains("kem",await Ask("chuyển qua cà phê"));
        var text=await Ask("từ 39 nghìn nha");
        Assert.Contains("phin",text);
        Assert.DoesNotContain("gừng",text);
    }

    [Fact]
    public async Task ContradictionNeverCallsGenerator()
    {
        Assert.Contains("?",await Ask("cần ly trên 52k nhưng dưới 48k"));
        Assert.Empty(model.ReceivedCalls());
    }

    [Fact]
    public async Task MissingReferentAsksBeforeCallingModel()
    {
        Assert.Contains("?",await Ask("Cho hỏi giá ly đó với ạ"));
        Assert.Empty(model.ReceivedCalls());
    }

    [Theory]
    [InlineData("Lấy trà sữa theo giá ban đầu")]
    [InlineData("lay tra sua theo gia ban dau")]
    public async Task OriginalPriceIsNotStrawberry(string question)
    {
        await Ask("cà phê tối đa 34k");
        var reply=await Ask(question);
        Assert.Contains("sen",reply);
        Assert.DoesNotContain("đào",reply);
    }

    [Theory]
    [InlineData("Xin vài ly trà sữa trong khoảng 29–33k")]
    [InlineData("xin vai ly tra sua toi da 33k")]
    public async Task QuantityIsNotLychee(string question)
    {
        Assert.Contains("sen",await Ask(question));
    }

    [Fact]
    public async Task NegativeFollowupReplacesPositiveFlavor()
    {
        Assert.Contains("đào",await Ask("trà sữa đào dưới 45 nghìn"));
        var reply=await Ask("thôi, tránh đào");
        Assert.Contains("sen",reply);
        Assert.DoesNotContain("đào",reply);
        Assert.DoesNotContain("gừng",reply);
    }

    [Fact]
    public async Task InvalidVoteCannotAddHiddenOrExpensiveDrinks()
    {
        using var trace=new ChatMetrics();
        await Ask("Trà sữa từ 30k đến 38k");
        Assert.Equal(new[]{101,102},trace.Ids);
        Assert.Contains("LLM",trace.Paths);
    }

    [Fact]
    public async Task RemoteToolChoiceIsRecheckedAgainstBudget()
    {
        var menu=Substitute.For<IMenuService>();
        menu.GetProductsAsync(Arg.Any<ProductQuery>(),Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<ProductDto>>([
                new(301,21,"Nước ép","Ép lê",28000,null,true,default),
                new(302,21,"Nước ép","Ép táo",51000,null,true,default),
                new(303,22,"Sinh tố","Sinh tố bơ",29000,null,true,default)
            ]));
        var tools=new MenuTools(menu,Substitute.For<IRecommendationService>(),
            new MenuIndex(Substitute.For<IEmbeddingGenerator<string,Embedding<float>>>()));
        var remote=new MenuChatService(model,tools,new ChatSessions(new MemoryCache(new MemoryCacheOptions())));
        model.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(),Arg.Any<ChatOptions>(),Arg.Any<CancellationToken>())
            .Returns(new ChatResponse(new ChatMessage(ChatRole.Assistant,
                [new FunctionCallContent("test","search_menu",new Dictionary<string,object?>())])),
                new ChatResponse(new ChatMessage(ChatRole.Assistant,
                    """{"kind":"menu","products":[302,303,301,987]}""")));
        using var trace=new ChatMetrics();
        await remote.ReplyAsync("guest",new(id,"Tìm nước ép dưới 32k"),default);
        Assert.Equal(new[]{301},trace.Ids);
    }

    [Fact]
    public async Task GenerationDeadlineKeepsEligibleIdsOnly()
    {
        model.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(),Arg.Any<ChatOptions>(),Arg.Any<CancellationToken>())
            .Returns(Task.FromException<ChatResponse>(new TimeoutException()));
        using var trace=new ChatMetrics();
        var text=await Ask("Trà sữa không quá 38 ngàn");
        Assert.Equal("timeout",trace.Error);
        Assert.Equal(new[]{101,102},trace.Ids);
        Assert.DoesNotContain("fallback",trace.Paths);
        Assert.DoesNotContain("gừng",text);
    }
}
