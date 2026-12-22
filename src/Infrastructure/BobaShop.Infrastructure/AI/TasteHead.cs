using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace BobaShop.Infrastructure.AI;

// Frozen Qwen3 representations, supervised linear classification head.
// No user text is retained in the model or in a cross-session cache.
public sealed class TasteHead(HttpClient http, IConfiguration config)
{
    private record Parameters(string Model, string[] Labels, float[] Mean, float[][] Weights);
    private record EmbeddingResult(float[][] Embeddings, long? load_duration);
    private static readonly Lazy<Parameters> Head = new(() =>
    {
        using var data = typeof(TasteHead).Assembly.GetManifestResourceStream("TasteHead.json")!;
        return JsonSerializer.Deserialize<Parameters>(data)!;
    });

    public async Task<string?> PredictAsync(string text, CancellationToken ct)
    {
        var head = Head.Value;
        if (config["Chat:Model"] != head.Model) return null;
        EmbeddingResult result;
        using (ChatMetrics.Measure("tasteEmbedding","RAG"))
        {
            using var response = await http.PostAsJsonAsync("http://127.0.0.1:11434/api/embed",
                new { model = head.Model, input = text, keep_alive = "30m" }, ct);
            response.EnsureSuccessStatusCode();
            result = (await response.Content.ReadFromJsonAsync<EmbeddingResult>(ct))!;
        }
        if (ChatMetrics.Current is {} metrics) metrics.LoadMs = result.load_duration / 1e6;
        using var elapsed = ChatMetrics.Measure("tasteHead");
        var vector = result.Embeddings.Single();
        if (vector.Length != head.Mean.Length) return null;
        for (int j = 0; j < vector.Length; j++) vector[j] -= head.Mean[j];
        var scores = head.Weights.Select((row, index) =>
        {
            double score = 0;
            for (int j = 0; j < row.Length; j++) score += vector[j] * row[j];
            return (Label: head.Labels[index], Score: score);
        }).OrderByDescending(x => x.Score).ToArray();
        return scores[0].Label != "other" && scores[0].Score - scores[1].Score > 0.02
            ? scores[0].Label : null;
    }
}
