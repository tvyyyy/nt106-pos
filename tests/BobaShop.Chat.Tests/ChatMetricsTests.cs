using BobaShop.Infrastructure.AI;

public class ChatMetricsTests
{
    [Fact]
    public async Task ConcurrentRequestsKeepTheirOwnCounters()
    {
        using var parent = new ChatMetrics();
        await Task.WhenAll(Enumerable.Range(1, 8).Select(async id =>
        {
            using var request = new ChatMetrics { Ids = [id] };
            using (ChatMetrics.Measure("generation", "LLM"))
            {
                await Task.Yield();
                Assert.Same(request, ChatMetrics.Current);
                Assert.Equal(id, ChatMetrics.Current!.Ids.Single());
            }
            Assert.Contains("LLM", request.Paths);
            Assert.True(request.Ms["generation"] > 0);
        }));
        Assert.Same(parent, ChatMetrics.Current);
        Assert.DoesNotContain("LLM", parent.Paths);
        Assert.Empty(parent.Ids);
    }

    [Fact]
    public void NoTraceOutsideRequest()
    {
        Assert.Null(ChatMetrics.Measure("embedding", "RAG"));
    }
}
