using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackTerminalsApi
{
    [Post("/terminal/{id}/event")]
    Task<ApiResponse<Response>> SendEvent(string id, [Body] TerminalSendEvent? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/terminal/{terminalId}/event/{eventId}")]
    Task<ApiResponse<Response>> GetEventStatus(string terminalId, string eventId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/terminal/{terminalId}/presence")]
    Task<ApiResponse<TerminalGetStatusResponse>> GetTerminalStatus(string terminalId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/terminal")]
    Task<ApiResponse<TerminalListsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/terminal/{terminalId}")]
    Task<ApiResponse<TerminalGetResponse>> Get(string terminalId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/terminal/{terminalId}")]
    Task<ApiResponse<TerminalUpdateResponse>> Update(string terminalId, [Body] TerminalUpate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/terminal/commission_device")]
    Task<ApiResponse<TerminalCommissionDeviceResponse>> Commission([Body] TerminalActivationToggle? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/terminal/decommission_device")]
    Task<ApiResponse<TerminalDecommissionDeviceResponse>> Decommission([Body] TerminalActivationToggle? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
