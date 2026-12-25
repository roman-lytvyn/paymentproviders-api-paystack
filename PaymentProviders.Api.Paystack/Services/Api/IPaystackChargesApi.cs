using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackChargesApi
{
    [Post("/charge")]
    Task<ApiResponse<ChargeCreateResponse>> Create([Body] ChargesCreateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charge/submit_pin")]
    Task<ApiResponse<ChargeSubmitPinResponse>> SubmitPin([Body] ChargeSubmitPin? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charge/submit_otp")]
    Task<ApiResponse<ChargeSubmitOtpResponse>> SubmitOtp([Body] ChargeSubmitOTP? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charge/submit_phone")]
    Task<ApiResponse<ChargeSubmitPhoneResponse>> SubmitPhone([Body] ChargeSubmitPhone? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charge/submit_birthday")]
    Task<ApiResponse<ChargeSubmitBirthdayResponse>> SubmitBirthday([Body] ChargeSubmitBirthday? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charge/submit_address")]
    Task<ApiResponse<Response>> SubmitAddress([Body] ChargeSubmitAddress? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/charge/{reference}")]
    Task<ApiResponse<ChargeCheckPendingResponse>> CheckPending(string reference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
