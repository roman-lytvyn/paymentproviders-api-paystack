using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Webhooks;

/// <summary>A webhook event.</summary>
[JsonConverter(typeof(PaystackEventConverter))]
public class PaystackEvent
{
	/// <summary>Type of the event, such as <c>charge.success</c>.</summary>
	[JsonProperty("event")]
	public string? Event { get; set; }

	/// <summary>What the event is about. The event type decides which property is set.</summary>
	[JsonProperty("data")]
	public PaystackEventData Data { get; set; } = new();
}
