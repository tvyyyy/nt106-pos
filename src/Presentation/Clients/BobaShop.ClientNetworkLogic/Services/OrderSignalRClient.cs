using BobaShop.Application.Common;
using BobaShop.Application.Common.Constants;
using BobaShop.Application.DTOs.Orders;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;

namespace BobaShop.ClientNetworkLogic.Services;

public sealed class OrderSignalRClient : IAsyncDisposable
{
    private readonly string _hubUrl;
    private readonly string? _explicitToken;
    private HubConnection? _connection;

    public event Action<OrderDto>? OrderCreated;
    public event Action<OrderStatusChangedDto>? OrderStatusChanged;

    public OrderSignalRClient(string? baseAddress = null, string? accessToken = null)
    {
        var trimmed = (baseAddress ?? ApiSettings.BaseUrl).TrimEnd('/');
        _hubUrl = $"{trimmed}{ApiRoutes.Hubs.Orders}";
        _explicitToken = accessToken;
    }

    public async Task StartAsync(CancellationToken ct = default)
    {
        if (_connection is not null) return;

        _connection = new HubConnectionBuilder()
            .WithUrl(_hubUrl, options =>
            {
                options.AccessTokenProvider = () =>
                {
                    var token = !string.IsNullOrWhiteSpace(_explicitToken)
                        ? _explicitToken
                        : SessionManager.Current.AccessToken;
                    return Task.FromResult<string?>(token);
                };
            })
            .AddJsonProtocol(options => ApiJson.Configure(options.PayloadSerializerOptions))
            .WithAutomaticReconnect()
            .Build();

        _connection.On<OrderDto>(HubEvents.OrderCreated, order => OrderCreated?.Invoke(order));
        _connection.On<OrderStatusChangedDto>(HubEvents.OrderStatusChanged, change => OrderStatusChanged?.Invoke(change));

        await _connection.StartAsync(ct);
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
            _connection = null;
        }
    }
}
