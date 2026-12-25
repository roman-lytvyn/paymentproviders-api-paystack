using System.Net;

namespace PaymentProviders.Api.Paystack;

/// <summary>The outcome of one Paystack call. API errors are returned here, not thrown.</summary>
public partial class PaystackResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Paystack returned, when the call failed.</summary>
	public PaystackError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
