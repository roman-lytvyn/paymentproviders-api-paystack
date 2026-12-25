using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackTransactionsApi
{
    [Post("/transaction/initialize")]
    Task<ApiResponse<TransactionInitializeResponse>> Initialize([Body] TransactionInitialize? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transaction/charge_authorization")]
    Task<ApiResponse<ChargeAuthorizationResponse>> ChargeAuthorization([Body] TransactionChargeAuthorization? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transaction/partial_debit")]
    Task<ApiResponse<TransactionPartialDebitResponse>> PartialDebit([Body] TransactionPartialDebit? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transaction/verify/{reference}")]
    Task<ApiResponse<TransactionVerifyResponse>> Verify(string reference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transaction")]
    Task<ApiResponse<TransactionListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transaction/{id}")]
    Task<ApiResponse<TransactionFetchResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transaction/timeline/{id}")]
    Task<ApiResponse<TransactionTimelineResponse>> Timeline(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transaction/totals")]
    Task<ApiResponse<TransactionTotalsResponse>> Totals([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transaction/export")]
    Task<ApiResponse<TransactionExportResponse>> Export([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
