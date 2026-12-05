using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackPaymentRequestsApi
{
    [Get("/paymentrequest")]
    Task<ApiResponse<PaymentRequestListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/paymentrequest")]
    Task<ApiResponse<PaymentRequestCreateResponse>> Create([Body] PaymentRequestCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/paymentrequest/{id}")]
    Task<ApiResponse<PaymentRequestListResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/paymentrequest/{id}")]
    Task<ApiResponse<PaymentRequestUpdateResponse>> Update(string id, [Body] PaymentRequestUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/paymentrequest/verify/{id}")]
    Task<ApiResponse<PaymentRequestVerifyResponse>> Verify(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/paymentrequest/notify/{id}")]
    Task<ApiResponse<PaymentRequestSendNotificationResponse>> Notify(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/paymentrequest/totals")]
    Task<ApiResponse<PaymentRequestTotalResponse>> Totals([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/paymentrequest/finalize/{id}")]
    Task<ApiResponse<PaymentRequestFinalizeResponse>> Finalize(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/paymentrequest/archive/{id}")]
    Task<ApiResponse<PaymentRequestArchiveResponse>> Archive(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
