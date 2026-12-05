using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class VirtualTerminalsService
{
    private readonly PaystackTransport _transport;

    internal VirtualTerminalsService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Virtual Terminals. List Virtual Terminals on your integration</summary>
    public Task<PaystackResponse<VirtualTerminalListResponse>> ListAsync(VirtualTerminalsListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualTerminalsApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Virtual Terminal. Create a Virtual Terminal on your integration</summary>
    public Task<PaystackResponse<VirtualTerminalCreateResponse>> CreateAsync(VirtualTerminalCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualTerminalsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Virtual Terminal. Fetch a Virtual Terminal on your integration</summary>
    public Task<PaystackResponse<VirtualTerminalFetchResponse>> GetAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualTerminalsApi.Get(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Virtual Terminal. Update a Virtual Terminal on your integration</summary>
    public Task<PaystackResponse<VirtualTerminalUpdateResponse>> UpdateAsync(string code, VirtualTerminalUpdate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualTerminalsApi.Update(code, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Deactivate Virtual Terminal. Deactivate a Virtual Terminal on your integration</summary>
    public Task<PaystackResponse<VirtualTerminalDeactivateResponse>> DeactivateAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualTerminalsApi.Deactivate(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Assign Destination to Virtual Terminal. Add a destination (WhatsApp number) to a Virtual Terminal on your integration</summary>
    public Task<PaystackResponse<VirtualTerminalDestinationAssignResponse>> DestinationAssignAsync(string code, VirtualTerminalDestinationAssign? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualTerminalsApi.DestinationAssign(code, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Unassign Destination from Virtual Terminal. Unassign a destination (WhatsApp Number) from a Virtual Terminal on your integration</summary>
    public Task<PaystackResponse<VirtualTerminalDestinationUnassignResponse>> DestinationUnassignAsync(string code, VirtualTerminalDestinationUnassign? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualTerminalsApi.DestinationUnassign(code, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Add Split Code to Virtual Terminal.</summary>
    public Task<PaystackResponse<VirtualTerminalAddSplitCodeResponse>> AddSplitCodeAsync(string code, VirtualTerminalAddSplitCode? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualTerminalsApi.AddSplitCode(code, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Remove Split Code from Virtual Terminal.</summary>
    public Task<PaystackResponse<VirtualTerminalDeleteSplitCodeResponse>> DeleteSplitCodeAsync(string code, VirtualTerminalDeleteSplitCode? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualTerminalsApi.DeleteSplitCode(code, request, _transport.Headers(requestOptions), cancellationToken));
}
