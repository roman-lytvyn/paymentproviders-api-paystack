using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using Refit;

namespace PaymentProviders.Api.Paystack.Services.Api;

internal interface IPaystackIntegrationApi
{
    [Get("/integration/payment_session_timeout")]
    Task<ApiResponse<ControlPanelFetchPaymentSessionTimeoutResponse>> GetPaymentSessionTimeout([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/integration/payment_session_timeout")]
    Task<ApiResponse<ControlPanelUpdatePaymentSessionTimeoutResponse>> UpdatePaymentSessionTimeout([Body] PaymentSession? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
