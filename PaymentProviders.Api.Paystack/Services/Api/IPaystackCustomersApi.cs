using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackCustomersApi
{
    [Get("/customer")]
    Task<ApiResponse<CustomerListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customer")]
    Task<ApiResponse<CustomerCreateResponse>> Create([Body] CustomerCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customer/{code}")]
    Task<ApiResponse<CustomerFetchResponse>> Get(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/customer/{code}")]
    Task<ApiResponse<CustomerUpdateResponse>> Update(string code, [Body] CustomerUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customer/set_risk_action")]
    Task<ApiResponse<CustomerWhitelistBlacklistResponse>> SetRiskAction([Body] CustomerRiskAction? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customer/{code}/identification")]
    Task<ApiResponse<CustomerValidateResponse>> Validate(string code, [Body] CustomerValidate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customer/authorization/initialize")]
    Task<ApiResponse<CustomerAuthorizationInitializeResponse>> InitializeAuthorization([Body] CustomerAuthorizationInitializeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customer/authorization/verify/{reference}")]
    Task<ApiResponse<CustomerAuthorizationVerifyResponse>> VerifyAuthorization(string reference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customer/authorization/deactivate")]
    Task<ApiResponse<CustomerDeactivateAuthorizationResponse>> DeactivateAuthorization([Body] CustomerDeactivateAuthorization? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customer/{id}/initialize-direct-debit")]
    Task<ApiResponse<CustomerInitializeDirectDebitResponse>> InitializeDirectDebit(string id, [Body] CustomerInitializeDirectDebitRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/customer/{id}/directdebit-activation-charge")]
    Task<ApiResponse<CustomerDirectDebitActivationChargeResponse>> DirectDebitActivationCharge(string id, [Body] CustomerDirectDebitActivationChargeRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customer/{id}/directdebit-mandate-authorizations")]
    Task<ApiResponse<CustomerFetchMandateAuthorizationsResponse>> GetMandateAuthorizations(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
