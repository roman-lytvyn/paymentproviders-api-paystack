using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackSubaccountsApi
{
    [Get("/subaccount")]
    Task<ApiResponse<SubaccountListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/subaccount")]
    Task<ApiResponse<SubaccountCreateResponse>> Create([Body] SubaccountCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/subaccount/{code}")]
    Task<ApiResponse<SubaccountFetchResponse>> Get(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/subaccount/{code}")]
    Task<ApiResponse<SubaccountUpdateResponse>> Update(string code, [Body] SubaccountUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
