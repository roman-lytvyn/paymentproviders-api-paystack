using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class IntegrationService
{
    private readonly PaystackTransport _transport;

    internal IntegrationService(PaystackTransport transport) => _transport = transport;

    /// <summary>Fetch Payment Session Timeout. Fetch the session timeout of a transaction</summary>
    public Task<PaystackResponse<ControlPanelFetchPaymentSessionTimeoutResponse>> GetPaymentSessionTimeoutAsync(PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntegrationApi.GetPaymentSessionTimeout(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Payment Session Timeout. Update the session timeout of a transaction</summary>
    public Task<PaystackResponse<ControlPanelUpdatePaymentSessionTimeoutResponse>> UpdatePaymentSessionTimeoutAsync(PaymentSession? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntegrationApi.UpdatePaymentSessionTimeout(request, _transport.Headers(requestOptions), cancellationToken));
}
