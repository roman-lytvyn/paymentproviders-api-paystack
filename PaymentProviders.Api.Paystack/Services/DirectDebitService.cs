using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class DirectDebitService
{
    private readonly PaystackTransport _transport;

    internal DirectDebitService(PaystackTransport transport) => _transport = transport;

    /// <summary>Trigger Activation Charge. Trigger activation charge for specified customers</summary>
    public Task<PaystackResponse<DirectDebitActivationChargeResponse>> TriggerActivationChargeAsync(DirectDebitActivationChargeRequest request, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DirectDebitApi.TriggerActivationCharge(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List Mandate Authorizations. Get a list of all the direct debit mandates on your integration</summary>
    public Task<PaystackResponse<CustomerFetchMandateAuthorizationsResponse>> ListMandateAuthorizationsAsync(DirectDebitListMandateAuthorizationsOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DirectDebitApi.ListMandateAuthorizations(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
