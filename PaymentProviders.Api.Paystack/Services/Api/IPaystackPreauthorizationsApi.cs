using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackPreauthorizationsApi
{
    [Post("/preauthorization/initialize")]
    Task<ApiResponse<PreauthorizationsInitializeResponse>> Initialize([Body] PreauthorizationInitializeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/preauthorization/reserve_authorization")]
    Task<ApiResponse<PreauthorizationsReserveResponse>> Reserve([Body] PreauthorizationReserveRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/preauthorization/capture")]
    Task<ApiResponse<PreauthorizationsCaptureResponse>> Capture([Body] PreauthorizationCaptureRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/preauthorization/release")]
    Task<ApiResponse<PreauthorizationsReleaseResponse>> Release([Body] PreauthorizationReleaseRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/preauthorization/{reference}")]
    Task<ApiResponse<PreauthorizationsVerifyResponse>> Verify(string reference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/preauthorization")]
    Task<ApiResponse<PreauthorizationsListResponse>> List([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
