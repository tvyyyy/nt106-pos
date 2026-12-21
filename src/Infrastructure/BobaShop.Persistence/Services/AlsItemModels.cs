using System.Text.Json;

namespace BobaShop.Persistence.Services;

internal static class AlsItemModels
{
    private sealed record Item(double[] Vector, double Prior);
    private static readonly Dictionary<string, Dictionary<string, Item>> Models = Load();

    private static Dictionary<string, Dictionary<string, Item>> Load()
    {
        using var stream = typeof(AlsItemModels).Assembly.GetManifestResourceStream("AlsItems.json")
            ?? throw new InvalidOperationException("Missing ALS item models");
        return JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, Item>>>(stream)!;
    }

    public static double Score(string candidate, IReadOnlyDictionary<string, long> history)
    {
        double total = 0;
        int count = 0;
        foreach (var model in Models.Values)
        {
            if (!model.TryGetValue(candidate, out var item) || !item.Vector.Any(x => x != 0)) continue;
            if (history.Count == 0)
            {
                total += item.Prior;
                count++;
                continue;
            }

            double sum = 0, weight = 0;
            foreach (var (name, quantity) in history)
            {
                if (!model.TryGetValue(name, out var source) || !source.Vector.Any(x => x != 0)) continue;
                // Both vectors were normalized at export, so their dot product is cosine similarity.
                double similarity = 0;
                for (int i = 0; i < source.Vector.Length; i++)
                    similarity += source.Vector[i] * item.Vector[i];
                sum += similarity * quantity;
                weight += quantity;
            }
            if (weight == 0) continue;
            total += sum / weight;
            count++;
        }
        return count == 0 ? 0 : total / count;
    }
}
