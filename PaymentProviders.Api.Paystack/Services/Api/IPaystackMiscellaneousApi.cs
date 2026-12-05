using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackMiscellaneousApi
{
    [Get("/decision/bin/{bin}")]
    Task<ApiResponse<VerificationResolveCardBINResponse>> ResolveCardBin(string bin, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/country")]
    Task<ApiResponse<MiscellaneousListCountriesResponse>> ListCountries([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/address_verification/states")]
    Task<ApiResponse<MiscellaneousListStatesResponse>> ListStates([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
