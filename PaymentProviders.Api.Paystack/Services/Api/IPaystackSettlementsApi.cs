using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackSettlementsApi
{
    [Get("/settlement")]
    Task<ApiResponse<Response>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/settlement/{id}/transactions")]
    Task<ApiResponse<Response>> ListTransactions(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
