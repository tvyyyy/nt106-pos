using Microsoft.Extensions.AI;
using BobaShop.Application.DTOs.Menu;

namespace BobaShop.Infrastructure.AI;

public sealed class MenuIndex(IEmbeddingGenerator<string, Embedding<float>> generator)
{
    private readonly SemaphoreSlim _gate = new(1);
    private Dictionary<string, ReadOnlyMemory<float>> _cache = [];
    public static double Cosine(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        if (a.Length != b.Length) throw new ArgumentException("Embedding dimension mismatch");
        double x = 0, y = 0, xy = 0;
        for (int i = 0; i < a.Length; i++)
        {
            x += a[i]*a[i]; y += b[i]*b[i]; xy += a[i]*b[i];
        }
        return x*y == 0 ? 0 : xy / Math.Sqrt(x*y);
    }

    public async Task<IEnumerable<ProductDto>> RankAsync(IEnumerable<ProductDto> products, string query, CancellationToken ct)
    {
        var entries = products.Select(p => (Item:p, Doc:$"{p.ProductName} | {p.CategoryName} | {p.Description}")).ToArray();
        if (entries.Length == 0) return [];
        await _gate.WaitAsync(ct);
        try
        {
            var docs = entries.Select(e => e.Doc).Distinct().ToArray();
            var missing = docs.Except(_cache.Keys).ToList();
            GeneratedEmbeddings<Embedding<float>> vectors;
            using (ChatMetrics.Measure("embedding","RAG"))
                vectors = await generator.GenerateAsync(missing.Append(query), cancellationToken:ct);
            ct.ThrowIfCancellationRequested();
            var current = _cache.Where(p => docs.Contains(p.Key)).ToDictionary();
            for (int j=0;j<missing.Count;j++) current[missing[j]] = vectors[j].Vector;
            _cache = current;
            var target = vectors[missing.Count].Vector;
            return entries.OrderByDescending(e => Cosine(current[e.Doc].Span, target.Span)).Select(e => e.Item).ToArray();
        }
        finally { _gate.Release(); }
    }
}
