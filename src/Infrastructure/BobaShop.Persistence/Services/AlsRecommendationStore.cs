using System.Text.Json;
using System.Text.Json.Serialization;

namespace BobaShop.Persistence.Services;

internal sealed class AlsRecommendationStore
{
    private readonly string _filePath;
    private readonly object _lock = new();
    private DateTime _lastWriteUtc = DateTime.MinValue;
    private AlsSnapshot? _snapshot;

    public AlsRecommendationStore(string? configuredPath)
    {
        _filePath = string.IsNullOrWhiteSpace(configuredPath)
            ? Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "ml", "artifacts", "bobashop", "recommendations.json"))
            : Path.GetFullPath(configuredPath);
    }

    public IReadOnlyList<AlsItemScore>? GetForUser(int userId)
    {
        var snapshot = GetSnapshot();
        if (snapshot is null)
        {
            return null;
        }

        return snapshot.Users.TryGetValue(userId.ToString(), out var items) ? items : null;
    }

    private AlsSnapshot? GetSnapshot()
    {
        lock (_lock)
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return _snapshot;
                }

                var writeUtc = File.GetLastWriteTimeUtc(_filePath);
                if (_snapshot is not null && writeUtc == _lastWriteUtc)
                {
                    return _snapshot;
                }

                var json = File.ReadAllText(_filePath);
                var parsed = JsonSerializer.Deserialize<AlsSnapshot>(json);
                if (parsed is null || string.IsNullOrWhiteSpace(parsed.ModelVersion) || parsed.Users is null)
                {
                    return _snapshot;
                }

                _snapshot = parsed;
                _lastWriteUtc = writeUtc;
                return _snapshot;
            }
            catch
            {
                // Keep the last valid snapshot if reload fails.
                return _snapshot;
            }
        }
    }

    internal sealed class AlsSnapshot
    {
        [JsonPropertyName("modelVersion")]
        public string ModelVersion { get; set; } = string.Empty;

        [JsonPropertyName("generatedAtUtc")]
        public string? GeneratedAtUtc { get; set; }

        [JsonPropertyName("users")]
        public Dictionary<string, List<AlsItemScore>> Users { get; set; } = new();
    }

    internal sealed class AlsItemScore
    {
        [JsonPropertyName("productId")]
        public int ProductId { get; set; }

        [JsonPropertyName("score")]
        public double Score { get; set; }
    }
}
