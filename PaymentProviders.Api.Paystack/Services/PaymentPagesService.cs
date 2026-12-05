using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class PaymentPagesService
{
    private readonly PaystackTransport _transport;

    internal PaymentPagesService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Pages. List all previously created payment pages</summary>
    public Task<PaystackResponse<PageListResponse>> ListAsync(PaymentPagesListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentPagesApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Page. Create a webpage to receive payments</summary>
    public Task<PaystackResponse<PageCreateResponse>> CreateAsync(PageCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentPagesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Page. Get a previously created payment page</summary>
    public Task<PaystackResponse<PageFetchResponse>> GetAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentPagesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Page. Update a previously created payment page</summary>
    public Task<PaystackResponse<PageUpdateResponse>> UpdateAsync(string id, PageUpdate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentPagesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Check Slug Availability. Check if a custom slug is available for use when creating a payment page</summary>
    public Task<PaystackResponse<PageCheckSlugAvailabilityResponse>> CheckSlugAvailabilityAsync(string slug, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentPagesApi.CheckSlugAvailability(slug, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Add Products. Add products to a previously created payment page. You can only add products to pages that was created with a <c>product</c> type.</summary>
    public Task<PaystackResponse<PageAddProductsResponse>> AddProductsAsync(string id, PageProduct? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentPagesApi.AddProducts(id, request, _transport.Headers(requestOptions), cancellationToken));
}
