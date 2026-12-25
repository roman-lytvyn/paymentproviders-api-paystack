using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackBalanceApi
{
    [Get("/balance")]
    Task<ApiResponse<BalanceCheckResponse>> Get([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/balance/ledger")]
    Task<ApiResponse<BalanceFetchLedgerResponse>> Ledger([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
