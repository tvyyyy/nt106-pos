using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BobaShop.Application.Common;
using BobaShop.Application.Common.Constants;
using BobaShop.Application.DTOs.Menu;
using BobaShop.Application.DTOs.Orders;
using BobaShop.Domain.Enums;

namespace BobaShop.ClientNetworkLogic.Services;

public sealed class OrderApiService : IDisposable
{
    private readonly HttpClient _http;
    private readonly ApiClient _apiClient;
    private readonly bool _ownsClient;

    public OrderApiService(string? baseAddress = null)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseAddress ?? ApiSettings.BaseUrl, UriKind.Absolute),
            Timeout = TimeSpan.FromSeconds(20)
        };
        _apiClient = new ApiClient(_http, ownsClient: false);
        _ownsClient = true;
    }

    public async Task<ApiResult<IReadOnlyList<DiningTableDto>>> GetTablesAsync(string? accessToken = null, CancellationToken ct = default)
        => await _apiClient.GetAsync<IReadOnlyList<DiningTableDto>>(ApiRoutes.Tables.Base, ResolveToken(accessToken), ct);

    public async Task<ApiResult<IReadOnlyList<ToppingDto>>> GetToppingsAsync(string? accessToken = null, CancellationToken ct = default)
        => await _apiClient.GetAsync<IReadOnlyList<ToppingDto>>(ApiRoutes.Toppings.Base, ResolveToken(accessToken), ct);

    public Task<ApiResult<OrderDto>> CreateOrderAsync(CreateOrderRequest request, string? accessToken = null, CancellationToken ct = default)
        => SendDirectAsync<OrderDto>(HttpMethod.Post, ApiRoutes.Orders.Base, request, accessToken, ct);

    public Task<ApiResult<IReadOnlyList<OrderSummaryDto>>> GetMyOrdersAsync(
        OrderStatus? status = null, string? search = null, DateTime? from = null, DateTime? to = null,
        string? accessToken = null, CancellationToken ct = default)
    {
        var route = BuildQueryRoute(ApiRoutes.Orders.Base, status, search, from, to);
        return SendDirectAsync<IReadOnlyList<OrderSummaryDto>>(HttpMethod.Get, route, null, accessToken, ct);
    }

    public Task<ApiResult<OrderDto>> GetMyOrderByIdAsync(int orderId, string? accessToken = null, CancellationToken ct = default)
        => SendDirectAsync<OrderDto>(HttpMethod.Get, $"{ApiRoutes.Orders.Base}/{orderId}", null, accessToken, ct);

    public Task<ApiResult<bool>> CancelMyOrderAsync(int orderId, string? reason = null, string? accessToken = null, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Post, $"{ApiRoutes.Orders.Base}/{orderId}/cancel", new CancelOrderRequest { Reason = reason }, accessToken, ct);

    public Task<ApiResult<IReadOnlyList<OrderSummaryDto>>> GetManagerOrdersAsync(
        OrderStatus? status = null, string? search = null, DateTime? from = null, DateTime? to = null,
        string? accessToken = null, CancellationToken ct = default)
    {
        var route = BuildQueryRoute(ApiRoutes.Manager.Orders.Base, status, search, from, to);
        return SendDirectAsync<IReadOnlyList<OrderSummaryDto>>(HttpMethod.Get, route, null, accessToken, ct);
    }

    public Task<ApiResult<OrderDto>> GetManagerOrderByIdAsync(int orderId, string? accessToken = null, CancellationToken ct = default)
        => SendDirectAsync<OrderDto>(HttpMethod.Get, $"{ApiRoutes.Manager.Orders.Base}/{orderId}", null, accessToken, ct);

    public Task<ApiResult<bool>> UpdateManagerOrderStatusAsync(
        int orderId, OrderStatus status, string? reason = null, string? accessToken = null, CancellationToken ct = default)
    {
        var body = new UpdateOrderStatusRequest { Status = status, Reason = reason };
        return SendNoContentAsync(HttpMethod.Put, $"{ApiRoutes.Manager.Orders.Base}/{orderId}/status", body, accessToken, ct);
    }

    private static string BuildQueryRoute(string baseRoute, OrderStatus? status, string? search, DateTime? from, DateTime? to)
    {
        var query = new List<string>();
        if (status.HasValue) query.Add($"status={Uri.EscapeDataString(status.Value.ToString())}");
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search.Trim())}");
        if (from.HasValue) query.Add($"from={Uri.EscapeDataString(from.Value.ToString("O"))}");
        if (to.HasValue) query.Add($"to={Uri.EscapeDataString(to.Value.ToString("O"))}");
        return query.Count == 0 ? baseRoute : $"{baseRoute}?{string.Join("&", query)}";
    }

    private async Task<ApiResult<TResponse>> SendDirectAsync<TResponse>(
        HttpMethod method, string route, object? body, string? accessToken, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, route);
        request.Headers.Accept.ParseAdd("application/json");
        var token = ResolveToken(accessToken);
        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null)
            request.Content = JsonContent.Create(body, options: ApiJson.Options);

        try
        {
            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            var raw = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                var err = ExtractProblemMessage(raw, response.StatusCode);
                return ApiResult<TResponse>.Fail(err, response.StatusCode);
            }

            if (string.IsNullOrWhiteSpace(raw))
                return ApiResult<TResponse>.Fail("Máy chủ trả về dữ liệu rỗng.", response.StatusCode);

            var data = JsonSerializer.Deserialize<TResponse>(raw, ApiJson.Options);
            return data is null
                ? ApiResult<TResponse>.Fail("Không đọc được dữ liệu từ máy chủ.", response.StatusCode)
                : ApiResult<TResponse>.Ok("Thành công.", data, response.StatusCode);
        }
        catch (HttpRequestException)
        {
            return ApiResult<TResponse>.Fail("Không kết nối được máy chủ. Hãy kiểm tra Web API.");
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            return ApiResult<TResponse>.Fail("Máy chủ phản hồi quá lâu.");
        }
        catch (JsonException)
        {
            return ApiResult<TResponse>.Fail("Dữ liệu máy chủ trả về không đúng định dạng.");
        }
    }

    private async Task<ApiResult<bool>> SendNoContentAsync(
        HttpMethod method, string route, object? body, string? accessToken, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, route);
        request.Headers.Accept.ParseAdd("application/json");
        var token = ResolveToken(accessToken);
        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null)
            request.Content = JsonContent.Create(body, options: ApiJson.Options);

        try
        {
            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            if (response.IsSuccessStatusCode)
                return ApiResult<bool>.Ok("Thành công.", true, response.StatusCode);

            var raw = await response.Content.ReadAsStringAsync(ct);
            var err = ExtractProblemMessage(raw, response.StatusCode);
            return ApiResult<bool>.Fail(err, response.StatusCode);
        }
        catch (HttpRequestException)
        {
            return ApiResult<bool>.Fail("Không kết nối được máy chủ. Hãy kiểm tra Web API.");
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            return ApiResult<bool>.Fail("Máy chủ phản hồi quá lâu.");
        }
    }

    private static string? ResolveToken(string? explicitToken)
        => !string.IsNullOrWhiteSpace(explicitToken) ? explicitToken : SessionManager.Current.AccessToken;

    private static string ExtractProblemMessage(string raw, HttpStatusCode statusCode)
    {
        if (!string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);
                var root = doc.RootElement;
                if (root.ValueKind == JsonValueKind.Object)
                {
                    foreach (var key in new[] { "detail", "message", "title", "error" })
                    {
                        foreach (var prop in root.EnumerateObject())
                        {
                            if (string.Equals(prop.Name, key, StringComparison.OrdinalIgnoreCase) &&
                                prop.Value.ValueKind == JsonValueKind.String &&
                                !string.IsNullOrWhiteSpace(prop.Value.GetString()))
                            {
                                return prop.Value.GetString()!;
                            }
                        }
                    }
                }
            }
            catch
            {
            }
        }

        return statusCode switch
        {
            HttpStatusCode.Unauthorized => "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.",
            HttpStatusCode.Forbidden => "Bạn không có quyền thực hiện thao tác này.",
            HttpStatusCode.NotFound => "Không tìm thấy dữ liệu đơn hàng.",
            HttpStatusCode.Conflict => "Trạng thái đơn hàng hoặc bàn đã thay đổi. Vui lòng làm mới danh sách.",
            _ => $"Yêu cầu thất bại (HTTP {(int)statusCode})."
        };
    }

    public void Dispose()
    {
        _apiClient.Dispose();
        if (_ownsClient) _http.Dispose();
    }
}
