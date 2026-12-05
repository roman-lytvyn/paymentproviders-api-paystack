using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackVirtualTerminalsApi
{
    [Get("/virtual_terminal")]
    Task<ApiResponse<VirtualTerminalListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/virtual_terminal")]
    Task<ApiResponse<VirtualTerminalCreateResponse>> Create([Body] VirtualTerminalCreate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/virtual_terminal/{code}")]
    Task<ApiResponse<VirtualTerminalFetchResponse>> Get(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/virtual_terminal/{code}")]
    Task<ApiResponse<VirtualTerminalUpdateResponse>> Update(string code, [Body] VirtualTerminalUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/virtual_terminal/{code}/deactivate")]
    Task<ApiResponse<VirtualTerminalDeactivateResponse>> Deactivate(string code, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/virtual_terminal/{code}/destination/assign")]
    Task<ApiResponse<VirtualTerminalDestinationAssignResponse>> DestinationAssign(string code, [Body] VirtualTerminalDestinationAssign? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/virtual_terminal/{code}/destination/unassign")]
    Task<ApiResponse<VirtualTerminalDestinationUnassignResponse>> DestinationUnassign(string code, [Body] VirtualTerminalDestinationUnassign? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/virtual_terminal/{code}/split_code")]
    Task<ApiResponse<VirtualTerminalAddSplitCodeResponse>> AddSplitCode(string code, [Body] VirtualTerminalAddSplitCode? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/virtual_terminal/{code}/split_code")]
    Task<ApiResponse<VirtualTerminalDeleteSplitCodeResponse>> DeleteSplitCode(string code, [Body] VirtualTerminalDeleteSplitCode? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
