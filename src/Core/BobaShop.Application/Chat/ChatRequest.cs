namespace BobaShop.Application.Chat;

public record ChatRequest(Guid SessionId, string Message);
public record ChatReply(string Text)
{
    public int[] ProductIds { get; init; } = [];
    public string? CardIntro { get; init; }
}
public interface IMenuChat
{
    Task<ChatReply> ReplyAsync(string user, ChatRequest request, CancellationToken ct);
}
