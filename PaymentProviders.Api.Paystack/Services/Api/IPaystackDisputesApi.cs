using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackDisputesApi
{
    [Get("/dispute")]
    Task<ApiResponse<DisputeListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/dispute/{id}")]
    Task<ApiResponse<DisputeFetchResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/dispute/{id}")]
    Task<ApiResponse<DisputeUpdateResponse>> Update(string id, [Body] DisputeUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/dispute/{id}/upload_url")]
    Task<ApiResponse<DisputeUploadURLResponse>> UploadUrl(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/dispute/export")]
    Task<ApiResponse<DisputeExportResponse>> Export([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/dispute/transaction/{id}")]
    Task<ApiResponse<DisputeListTransactionResponse>> ListByTransaction(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/dispute/{id}/resolve")]
    Task<ApiResponse<DisputeResolveResponse>> Resolve(string id, [Body] DisputeResolve? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/dispute/{id}/evidence")]
    Task<ApiResponse<DisputeAddEvidenceResponse>> Evidence(string id, [Body] DisputeEvidence? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
