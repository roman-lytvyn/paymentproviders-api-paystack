using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class PreauthorizationsService
{
    private readonly PaystackTransport _transport;

    internal PreauthorizationsService(PaystackTransport transport) => _transport = transport;

    /// <summary>Start a preauthorization on the Paystack checkout.</summary>
    public Task<PaystackResponse<PreauthorizationsInitializeResponse>> InitializeAsync(PreauthorizationInitializeRequest request, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.Initialize(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Reserve an amount on a saved authorization.</summary>
    public Task<PaystackResponse<PreauthorizationsReserveResponse>> ReserveAsync(PreauthorizationReserveRequest request, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.Reserve(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Capture a reserved amount.</summary>
    public Task<PaystackResponse<PreauthorizationsCaptureResponse>> CaptureAsync(PreauthorizationCaptureRequest request, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.Capture(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Release a reserved amount.</summary>
    public Task<PaystackResponse<PreauthorizationsReleaseResponse>> ReleaseAsync(PreauthorizationReleaseRequest request, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.Release(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Verify a preauthorization.</summary>
    public Task<PaystackResponse<PreauthorizationsVerifyResponse>> VerifyAsync(string reference, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.Verify(reference, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List preauthorizations.</summary>
    public Task<PaystackResponse<PreauthorizationsListResponse>> ListAsync(PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.List(_transport.Headers(requestOptions), cancellationToken));
}
