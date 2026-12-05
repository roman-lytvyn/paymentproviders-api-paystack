using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class ApplePayService
{
    private readonly PaystackTransport _transport;

    internal ApplePayService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Domains. Lists all registered domains on your integration. Returns an empty array if no domains have been added.</summary>
    public Task<PaystackResponse<Response>> ListDomainsAsync(ApplePayListDomainsOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ApplePayApi.ListDomains(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Register Domain. Register a top-level domain or subdomain for your Apple Pay integration. &gt; This endpoint can only be called with one domain or subdomain at a time.</summary>
    public Task<PaystackResponse<ApplePayCreateOkModel>> RegisterDomainAsync(ApplePayParam? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ApplePayApi.RegisterDomain(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Unregister Domain. Unregister a top-level domain or subdomain previously used for your Apple Pay integration.</summary>
    public Task<PaystackResponse<Response>> UnregisterDomainAsync(ApplePayParam? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ApplePayApi.UnregisterDomain(request, _transport.Headers(requestOptions), cancellationToken));
}
