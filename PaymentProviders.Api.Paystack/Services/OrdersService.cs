using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class OrdersService
{
    private readonly PaystackTransport _transport;

    internal OrdersService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Orders. List the previously created orders</summary>
    public Task<PaystackResponse<OrderListResponse>> ListAsync(OrdersListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Order. Create an order for selected items</summary>
    public Task<PaystackResponse<OrderCreateResponse>> CreateAsync(OrderCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Order. Fetch the details of a previously created order</summary>
    public Task<PaystackResponse<OrderFetchResponse>> GetAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Product Orders. Fetch all orders for a particular product</summary>
    public Task<PaystackResponse<OrderFetchProductResponse>> ListByProductAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.ListByProduct(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Validate Order. Validate a pay for me order</summary>
    public Task<PaystackResponse<OrderValidateResponse>> ValidateAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Validate(code, _transport.Headers(requestOptions), cancellationToken));
}
