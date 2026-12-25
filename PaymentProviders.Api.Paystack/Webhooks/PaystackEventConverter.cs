using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Paystack.Models;

namespace PaymentProviders.Api.Paystack.Webhooks;

/// <summary>
/// Reads a webhook event. The event type decides which property of <see cref="PaystackEventData"/> the <c>data</c>
/// object is put into; events without a described model fill <see cref="PaystackEventData.Other"/>.
/// </summary>
internal sealed class PaystackEventConverter : JsonConverter<PaystackEvent>
{
	public override bool CanWrite => false;

	public override PaystackEvent? ReadJson(JsonReader reader, Type objectType, PaystackEvent? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		var body = JObject.Load(reader);
		var type = body.Value<string>("event");
		var result = new PaystackEvent { Event = type };
		if (body["data"] is not JObject obj)
			return result;

		var data = result.Data;
		if (type == PaystackEventTypes.ChargeSuccess || type == PaystackEventTypes.ChargeFailed)
			data.Transaction = obj.ToObject<TransactionVerifyResponseData>(serializer);
		else if (type != null && type.StartsWith("charge.dispute.", StringComparison.Ordinal))
			data.Dispute = obj.ToObject<DisputeFetchResponseData>(serializer);
		else if (type != null && type.StartsWith("transfer.", StringComparison.Ordinal))
			data.Transfer = obj.ToObject<TransferVerifyResponseData>(serializer);
		else if (type != null && type.StartsWith("refund.", StringComparison.Ordinal))
			data.Refund = obj.ToObject<RefundFetchResponseData>(serializer);
		else if (type == PaystackEventTypes.SubscriptionCreate || type == PaystackEventTypes.SubscriptionDisable || type == PaystackEventTypes.SubscriptionNotRenew)
			data.Subscription = obj.ToObject<SubscriptionFetchResponseData>(serializer);
		else if (type != null && type.StartsWith("paymentrequest.", StringComparison.Ordinal))
			data.PaymentRequest = obj.ToObject<PaymentRequestFinalizeResponseData>(serializer);
		else if (type != null && type.StartsWith("dedicatedaccount.", StringComparison.Ordinal))
			data.DedicatedAccount = obj.ToObject<DedicatedNubanFetchResponseData>(serializer);
		else
			data.Other = FreeFormMapConverter.From(obj);
		return result;
	}

	public override void WriteJson(JsonWriter writer, PaystackEvent? value, JsonSerializer serializer) =>
		throw new NotSupportedException();
}
