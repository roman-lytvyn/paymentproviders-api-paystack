using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class ProductsService
{
    private readonly PaystackTransport _transport;

    internal ProductsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Products. List all previously created products</summary>
    public Task<PaystackResponse<ProductListsResponse>> ListAsync(ProductsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Product. Create a new product on your integration</summary>
    public Task<PaystackResponse<ProductCreateResponse>> CreateAsync(ProductCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Product. Fetch a previously created product</summary>
    public Task<PaystackResponse<ProductFetchResponse>> GetAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update product. Update a previously created product</summary>
    public Task<PaystackResponse<ProductUpdateResponse>> UpdateAsync(string id, ProductUpdate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete Product. Delete a previously created product</summary>
    public Task<PaystackResponse<ProductDeleteResponse>> DeleteAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));
}
