using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class CapitecPayService
{
    private readonly PaystackTransport _transport;

    internal CapitecPayService(PaystackTransport transport) => _transport = transport;

    /// <summary>Check the status of a Capitec Pay charge.</summary>
    public Task<PaystackResponse<CapitecPayRequeryResponse>> RequeryAsync(string reference, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CapitecPayApi.Requery(reference, _transport.Headers(requestOptions), cancellationToken));
}
