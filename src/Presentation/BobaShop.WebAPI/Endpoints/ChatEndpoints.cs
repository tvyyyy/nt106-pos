using BobaShop.Application.Chat;
using BobaShop.Application.Common.Constants;
using BobaShop.Application.Contracts;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using System.Security.Claims;

namespace BobaShop.WebAPI.Endpoints;

public static class ChatEndpoints
{
    private static string? UserId(HttpContext ctx) =>
        ctx.User.FindFirstValue("sub") ?? ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);

    public static void AddChatLimit(this IServiceCollection services) => services.AddRateLimiter(options =>
    {
        options.AddPolicy("chat", ctx => RateLimitPartition.GetFixedWindowLimiter(UserId(ctx) ?? "anonymous",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
        options.OnRejected = async (rejected, ct) =>
        {
            rejected.HttpContext.Response.StatusCode = 429;
            await rejected.HttpContext.Response.WriteAsJsonAsync(ApiResponse<ChatReply>.Fail("Bạn hỏi hơi nhanh. Thử lại sau một phút nhé."), ct);
        };
    });

    public static void MapChat(this WebApplication app) =>
        app.MapPost(ApiRoutes.Chat, async (ChatRequest input, HttpContext ctx, CancellationToken ct) =>
        {
            if (UserId(ctx) is not string user) return Results.Unauthorized();
            if (input.SessionId == Guid.Empty || string.IsNullOrWhiteSpace(input.Message) || input.Message.Length > 300)
                return Results.BadRequest(ApiResponse<ChatReply>.Fail("Phiên không hợp lệ hoặc tin nhắn ngoài khoảng 1–300 ký tự."));
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(25));
            try
            {
                var chat = ctx.RequestServices.GetRequiredService<IMenuChat>();
                var reply = await chat.ReplyAsync(user, input, timeout.Token);
                return Results.Ok(ApiResponse<ChatReply>.Ok("OK", reply));
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                app.Logger.LogWarning("Chat unavailable: {Type}", ex.GetType().Name);
                return Results.Json(ApiResponse<ChatReply>.Fail("Tạm dùng tư vấn dự phòng."), statusCode: 503);
            }
        }).RequireAuthorization().RequireRateLimiting("chat");
}
