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

	/// <summary>What the event is about: an object for most events, a list for some.</summary>
	[JsonProperty("data")]
	public dynamic? Data { get; set; }

	/// <summary>The data read as <typeparamref name="T"/>.</summary>
	public T? ReadData<T>() where T : class =>
		Data?.ToObject<T>(JsonSerializer.Create(PaystackTransport.JsonSettings));
}
