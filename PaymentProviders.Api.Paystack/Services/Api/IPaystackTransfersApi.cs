using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackTransfersApi
{
    [Get("/transfer")]
    Task<ApiResponse<TransferListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transfer")]
    Task<ApiResponse<TransferCreateResponse>> Initiate([Body] TransferInitiate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transfer/finalize_transfer")]
    Task<ApiResponse<Response>> Finalize([Body] TransferFinalize? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transfer/bulk")]
    Task<ApiResponse<TransferBulkResponse>> Bulk([Body] TransferBulk? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transfer/{code}")]
    Task<ApiResponse<TransferFetchResponse>> Get(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transfer/verify/{reference}")]
    Task<ApiResponse<TransferVerifyResponse>> Verify(string reference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transfer/export")]
    Task<ApiResponse<Response>> Export([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transfer/resend_otp")]
    Task<ApiResponse<TransferResendsOtpResponse>> ResendOtp([Body] TransferResendOTP? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transfer/disable_otp")]
    Task<ApiResponse<TransferDisablesOtpResponse>> DisableOtp([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transfer/disable_otp_finalize")]
    Task<ApiResponse<TransferFinalizeDisablesOtpResponse>> DisableOtpFinalize([Body] TransferFinalizeDisableOTP? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transfer/enable_otp")]
    Task<ApiResponse<TransferEnablesOtpResponse>> EnableOtp([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
