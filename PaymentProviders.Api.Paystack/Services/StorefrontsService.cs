using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class StorefrontsService
{
    private readonly PaystackTransport _transport;

    internal StorefrontsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Storefronts. List the storefronts you previously created</summary>
    public Task<PaystackResponse<StorefrontListResponse>> ListAsync(StorefrontsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StorefrontsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Storefront. Create a digital shop to manage and display your products</summary>
    public Task<PaystackResponse<StorefrontCreateResponse>> CreateAsync(StorefrontCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StorefrontsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Storefront. Get the details of a previously created Storefront</summary>
    public Task<PaystackResponse<StorefrontFetchResponse>> GetAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StorefrontsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Storefront. Update the details of a previously created Storefront</summary>
    public Task<PaystackResponse<StorefrontUpdateResponse>> UpdateAsync(string id, StorefrontUpdate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StorefrontsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete Storefront. Delete a previously created Storefront</summary>
    public Task<PaystackResponse<StorefrontDeleteResponse>> DeleteAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StorefrontsApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Verify Storefront Slug. Verify the availability of a slug before using it for your Storefront</summary>
    public Task<PaystackResponse<Response>> VerifySlugAsync(string slug, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StorefrontsApi.VerifySlug(slug, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Storefront Orders. Fetch all orders in your Storefront</summary>
    public Task<PaystackResponse<Response>> GetOrdersAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StorefrontsApi.GetOrders(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List Storefront Products. List the products in a Storefront</summary>
    public Task<PaystackResponse<Response>> ListProductsAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StorefrontsApi.ListProducts(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Add Products to Storefront. Add previously created products to a Storefront</summary>
    public Task<PaystackResponse<Response>> AddProductsAsync(string id, StorefrontAddProducts? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StorefrontsApi.AddProducts(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Publish Storefront. Make your Storefront publicly available</summary>
    public Task<PaystackResponse<Response>> PublishAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StorefrontsApi.Publish(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Duplicate Storefront. Duplicate a previously created Storefront</summary>
    public Task<PaystackResponse<Response>> DuplicateAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StorefrontsApi.Duplicate(id, _transport.Headers(requestOptions), cancellationToken));
}
