using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackTransferRecipientsApi
{
    [Get("/transferrecipient")]
    Task<ApiResponse<TransferRecipientListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transferrecipient")]
    Task<ApiResponse<TransferRecipientCreateResponse>> Create([Body] TransferRecipientCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transferrecipient/bulk")]
    Task<ApiResponse<TransferRecipientBulkCreateResponse>> Bulk([Body] TransferRecipientBulk? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transferrecipient/{code}")]
    Task<ApiResponse<TransferRecipientFetchResponse>> Get(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/transferrecipient/{code}")]
    Task<ApiResponse<TransferRecipientUpdateResponse>> Update(string code, [Body] TransferRecipientUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/transferrecipient/{code}")]
    Task<ApiResponse<TransferRecipientDeleteResponse>> Delete(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
