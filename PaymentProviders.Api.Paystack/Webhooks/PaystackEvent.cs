using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Webhooks;

/// <summary>A webhook event.</summary>
public class PaystackEvent
{
	/// <summary>Type of the event, such as <c>charge.success</c>.</summary>
	[JsonProperty("event")]
	public string? Event { get; set; }

	[JsonProperty("data")]
	private JToken? RawData { get; set; }

	/// <summary>What the event is about. The event type decides which property is set.</summary>
	[JsonIgnore]
	public PaystackEventData Data { get; private set; } = new();

	[OnDeserialized]
	private void ReadData(StreamingContext context)
	{
		Data = PaystackEventData.Read(Event, RawData, JsonSerializer.Create(PaystackTransport.JsonSettings));
		RawData = null;
	}
}
