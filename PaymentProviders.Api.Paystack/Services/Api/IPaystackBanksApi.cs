using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackBanksApi
{
    [Get("/bank")]
    Task<ApiResponse<MiscellaneousListBanksResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/bank/resolve")]
    Task<ApiResponse<VerificationResolveAccountNumberResponse>> ResolveAccountNumber([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/bank/validate")]
    Task<ApiResponse<VerificationValidateAccountResponse>> ValidateAccountNumber([Body] BankValidateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
