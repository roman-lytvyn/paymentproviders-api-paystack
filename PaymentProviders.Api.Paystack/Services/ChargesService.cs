using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class ChargesService
{
    private readonly PaystackTransport _transport;

    internal ChargesService(PaystackTransport transport) => _transport = transport;

    /// <summary>Create Charge. Initiate a payment by integrating the payment channel of your choice.</summary>
    public Task<PaystackResponse<ChargeCreateResponse>> CreateAsync(ChargesCreateRequest? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Submit PIN. Submit PIN to continue a charge</summary>
    public Task<PaystackResponse<ChargeSubmitPinResponse>> SubmitPinAsync(ChargeSubmitPin? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.SubmitPin(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Submit OTP. Submit OTP to complete a charge</summary>
    public Task<PaystackResponse<ChargeSubmitOtpResponse>> SubmitOtpAsync(ChargeSubmitOTP? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.SubmitOtp(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Submit Phone. Submit phone number when requested</summary>
    public Task<PaystackResponse<ChargeSubmitPhoneResponse>> SubmitPhoneAsync(ChargeSubmitPhone? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.SubmitPhone(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Submit Birthday. Submit the customer's birthday when requested</summary>
    public Task<PaystackResponse<ChargeSubmitBirthdayResponse>> SubmitBirthdayAsync(ChargeSubmitBirthday? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.SubmitBirthday(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Submit Address. Send the details of the customer's address for address verification</summary>
    public Task<PaystackResponse<Response>> SubmitAddressAsync(ChargeSubmitAddress? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.SubmitAddress(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Check pending charge. When you get <c>pending</c> as a charge status or if there was an exception when calling any of the <c>/charge</c> endpoints, wait 10 seconds or more, then make a check to see if its status has changed. Don't call too early as you may get a lot more pending than you should.</summary>
    public Task<PaystackResponse<ChargeCheckPendingResponse>> CheckPendingAsync(string reference, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.CheckPending(reference, _transport.Headers(requestOptions), cancellationToken));
}
