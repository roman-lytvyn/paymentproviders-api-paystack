using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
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
	public Dictionary<string, dynamic>? Other { get; set; }

	internal static PaystackEventData Read(string? type, JToken? data, JsonSerializer serializer)
	{
		var result = new PaystackEventData();
		if (data is not JObject obj)
			return result;

		if (type == PaystackEventTypes.ChargeSuccess || type == PaystackEventTypes.ChargeFailed)
			result.Transaction = obj.ToObject<TransactionVerifyResponseData>(serializer);
		else if (type != null && type.StartsWith("charge.dispute.", StringComparison.Ordinal))
			result.Dispute = obj.ToObject<DisputeFetchResponseData>(serializer);
		else if (type != null && type.StartsWith("transfer.", StringComparison.Ordinal))
			result.Transfer = obj.ToObject<TransferVerifyResponseData>(serializer);
		else if (type != null && type.StartsWith("refund.", StringComparison.Ordinal))
			result.Refund = obj.ToObject<RefundFetchResponseData>(serializer);
		else if (type == PaystackEventTypes.SubscriptionCreate || type == PaystackEventTypes.SubscriptionDisable || type == PaystackEventTypes.SubscriptionNotRenew)
			result.Subscription = obj.ToObject<SubscriptionFetchResponseData>(serializer);
		else if (type != null && type.StartsWith("paymentrequest.", StringComparison.Ordinal))
			result.PaymentRequest = obj.ToObject<PaymentRequestFinalizeResponseData>(serializer);
		else if (type != null && type.StartsWith("dedicatedaccount.", StringComparison.Ordinal))
			result.DedicatedAccount = obj.ToObject<DedicatedNubanFetchResponseData>(serializer);
		else
			result.Other = obj.ToObject<Dictionary<string, dynamic>>(serializer);
		return result;
	}
}
