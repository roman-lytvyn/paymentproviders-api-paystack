using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackApplePayApi
{
    [Get("/apple-pay/domain")]
    Task<ApiResponse<Response>> ListDomains([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/apple-pay/domain")]
    Task<ApiResponse<ApplePayCreateOkModel>> RegisterDomain([Body] ApplePayParam? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/apple-pay/domain")]
    Task<ApiResponse<Response>> UnregisterDomain([Body] ApplePayParam? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
