namespace BobaShop.Application.Chat;

public record ChatRequest(Guid SessionId, string Message);
public record ChatReply(string Text);
public interface IMenuChat
{
    Task<ChatReply> ReplyAsync(string user, ChatRequest request, CancellationToken ct);
}
