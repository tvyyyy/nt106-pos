using System.Diagnostics;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BobaShop.Infrastructure.AI;

// Request-local counters only. Never collect user text, SQL arguments, tokens or model output.
public sealed class ChatMetrics : IDisposable
{
    private static readonly AsyncLocal<ChatMetrics?> Slot = new();
    private readonly ChatMetrics? previous = Slot.Value;
    private readonly long started = Stopwatch.GetTimestamp();
    public static ChatMetrics? Current => Slot.Value;
    public ChatMetrics() => Slot.Value = this;
    public void Dispose() => Slot.Value = previous;
    public readonly HashSet<string> Paths = ["rule"];
    public Dictionary<string,double> Ms { get; } = new()
        { ["sql"]=0, ["embedding"]=0, ["tasteEmbedding"]=0, ["tasteHead"]=0, ["generation"]=0, ["als"]=0 };
    public object? Slots { get; set; }
    public int Reads { get; set; }
    public double? LoadMs { get; set; }
    public string? Error { get; set; }
    public int[] Ids { get; set; } = [];
    public double Elapsed => Stopwatch.GetElapsedTime(started).TotalMilliseconds;
    public static IDisposable? Measure(string stage,string? path=null)
    {
        if (Current is not {} current) return null;
        if (path!=null) current.Paths.Add(path);
        return new Interval(current,stage);
    }

    private sealed class Interval(ChatMetrics owner,string stage) : IDisposable
    {
        private readonly long start = Stopwatch.GetTimestamp();
        public void Dispose() => owner.Ms[stage] += Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    }
}

public sealed class ChatSqlMetrics : DbCommandInterceptor
{
    public override ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command,
        CommandExecutedEventData data, DbDataReader result, CancellationToken cancellationToken = default)
    {
        if (ChatMetrics.Current is {} m)
        {
            m.Reads++;
            m.Ms["sql"] += data.Duration.TotalMilliseconds;
        }
        return ValueTask.FromResult(result);
    }
    public override Task CommandFailedAsync(DbCommand command, CommandErrorEventData data,
        CancellationToken cancellationToken = default)
    {
        if (ChatMetrics.Current is {} m) m.Ms["sql"] += data.Duration.TotalMilliseconds;
        return Task.CompletedTask;
    }
}
