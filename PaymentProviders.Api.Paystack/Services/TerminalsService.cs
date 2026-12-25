using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class TerminalsService
{
    private readonly PaystackTransport _transport;

    internal TerminalsService(PaystackTransport transport) => _transport = transport;

    /// <summary>Send Event. Send an event from your application to the Paystack Terminal</summary>
    public Task<PaystackResponse<Response>> SendEventAsync(string id, TerminalSendEvent? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.SendEvent(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Event Status. Check the status of an event sent to the Terminal</summary>
    public Task<PaystackResponse<Response>> GetEventStatusAsync(string terminalId, string eventId, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.GetEventStatus(terminalId, eventId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Terminal Status. Check the availiability of a Terminal before sending an event to it</summary>
    public Task<PaystackResponse<TerminalGetStatusResponse>> GetTerminalStatusAsync(string terminalId, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.GetTerminalStatus(terminalId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List Terminals. List the Terminals available on your integration</summary>
    public Task<PaystackResponse<TerminalListsResponse>> ListAsync(TerminalsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Terminal. Get the details of a Terminal</summary>
    public Task<PaystackResponse<TerminalGetResponse>> GetAsync(string terminalId, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.Get(terminalId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Terminal. Update the details of a Terminal</summary>
    public Task<PaystackResponse<TerminalUpdateResponse>> UpdateAsync(string terminalId, TerminalUpate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.Update(terminalId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Commission Terminal. Activate your debug device by linking it to your integration</summary>
    public Task<PaystackResponse<TerminalCommissionDeviceResponse>> CommissionAsync(TerminalActivationToggle? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.Commission(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Decommission Terminal. Unlink your debug device from your integration</summary>
    public Task<PaystackResponse<TerminalDecommissionDeviceResponse>> DecommissionAsync(TerminalActivationToggle? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.Decommission(request, _transport.Headers(requestOptions), cancellationToken));
}
