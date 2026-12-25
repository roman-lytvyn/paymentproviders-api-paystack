using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackDirectDebitApi
{
    [Put("/directdebit/activation-charge")]
    Task<ApiResponse<DirectDebitActivationChargeResponse>> TriggerActivationCharge([Body] DirectDebitActivationChargeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/directdebit/mandate-authorizations")]
    Task<ApiResponse<CustomerFetchMandateAuthorizationsResponse>> ListMandateAuthorizations([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
