using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackBulkChargesApi
{
    [Get("/bulkcharge")]
    Task<ApiResponse<BulkChargeListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/bulkcharge")]
    Task<ApiResponse<BulkChargeInitiateResponse>> Initiate([Body] List<BulkChargeInitiate>? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/bulkcharge/{code}")]
    Task<ApiResponse<BulkChargeFetchResponse>> Get(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/bulkcharge/{code}/charges")]
    Task<ApiResponse<BulkChargeFetchBulkBatchChargesResponse>> ListCharges(string code, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/bulkcharge/pause/{code}")]
    Task<ApiResponse<BulkChargePauseResponse>> Pause(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/bulkcharge/resume/{code}")]
    Task<ApiResponse<BulkChargeResumeResponse>> Resume(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
