using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackCapitecPayApi
{
    [Get("/capitec-pay/requery/{reference}")]
    Task<ApiResponse<CapitecPayRequeryResponse>> Requery(string reference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
