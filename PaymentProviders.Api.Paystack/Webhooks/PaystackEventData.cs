using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;
using PaymentProviders.Api.Paystack.Models;

namespace PaymentProviders.Api.Paystack.Webhooks;

/// <summary>
/// The data of a webhook event. The type of the event decides which property is set; events without a described
/// model fill <see cref="Other"/>.
/// </summary>
public class PaystackEventData
{
	/// <summary>Set for <c>charge.success</c> and <c>charge.failed</c>.</summary>
	public TransactionVerifyResponseData? Transaction { get; set; }

	/// <summary>Set for the <c>charge.dispute.*</c> events.</summary>
	public DisputeFetchResponseData? Dispute { get; set; }

	/// <summary>Set for the <c>transfer.*</c> events.</summary>
	public TransferVerifyResponseData? Transfer { get; set; }

	/// <summary>Set for the <c>refund.*</c> events.</summary>
	public RefundFetchResponseData? Refund { get; set; }

	/// <summary>Set for the <c>subscription.*</c> events that carry a subscription.</summary>
	public SubscriptionFetchResponseData? Subscription { get; set; }

	/// <summary>Set for the <c>paymentrequest.*</c> events.</summary>
	public PaymentRequestFinalizeResponseData? PaymentRequest { get; set; }

	/// <summary>Set for the <c>dedicatedaccount.*</c> events.</summary>
	public DedicatedNubanFetchResponseData? DedicatedAccount { get; set; }

	/// <summary>The data of every other event, as sent.</summary>
	[JsonConverter(typeof(FreeFormMapConverter))]
	public Dictionary<string, string>? Other { get; set; }
}
