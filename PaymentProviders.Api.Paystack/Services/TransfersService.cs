using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class TransfersService
{
    private readonly PaystackTransport _transport;

    internal TransfersService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Transfers. List the transfers made on your integration</summary>
    public Task<PaystackResponse<TransferListResponse>> ListAsync(TransfersListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Initiate Transfer. Send money to your customers</summary>
    public Task<PaystackResponse<TransferCreateResponse>> InitiateAsync(TransferInitiate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Initiate(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Finalize Transfer. Finalize an initiated transfer</summary>
    public Task<PaystackResponse<Response>> FinalizeAsync(TransferFinalize? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Finalize(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Initiate Bulk Transfer. Batch multiple transfers in a single request. You need to disable the Transfers OTP requirement to use this endpoint.</summary>
    public Task<PaystackResponse<TransferBulkResponse>> BulkAsync(TransferBulk? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Bulk(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Transfer. Get details of a transfer on your integration</summary>
    public Task<PaystackResponse<TransferFetchResponse>> GetAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Get(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Verify Transfer. Verify the status of a transfer on your integration</summary>
    public Task<PaystackResponse<TransferVerifyResponse>> VerifyAsync(string reference, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Verify(reference, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Export Transfers. Export a list of transfers carried out on your integration</summary>
    public Task<PaystackResponse<Response>> ExportAsync(TransfersExportOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Export(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Resend OTP for Transfer. Generates and send a new OTP to customer in the event they are having trouble receiving one.</summary>
    public Task<PaystackResponse<TransferResendsOtpResponse>> ResendOtpAsync(TransferResendOTP? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.ResendOtp(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Disable OTP for Transfers. This is used in the event that you want to be able to complete transfers programmatically without use of OTPs. No arguments required. You will get an OTP to complete the request.</summary>
    public Task<PaystackResponse<TransferDisablesOtpResponse>> DisableOtpAsync(PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.DisableOtp(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>Finalize Disabling OTP for Transfers. Finalize the request to disable OTP on your transfers</summary>
    public Task<PaystackResponse<TransferFinalizeDisablesOtpResponse>> DisableOtpFinalizeAsync(TransferFinalizeDisableOTP? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.DisableOtpFinalize(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Enable OTP requirement for Transfers. In the event that a customer wants to stop being able to complete transfers programmatically, this endpoint helps turn OTP requirement back on. No arguments required.</summary>
    public Task<PaystackResponse<TransferEnablesOtpResponse>> EnableOtpAsync(PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.EnableOtp(_transport.Headers(requestOptions), cancellationToken));
}
