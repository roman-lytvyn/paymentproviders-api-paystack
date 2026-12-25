using System.Reflection;
using PaymentProviders.Api.Paystack.Webhooks;

namespace PaymentProviders.Api.Paystack.IntegrationTests;

/// <summary>
/// The event types of <see cref="PaystackEventTypes"/> no test can have delivered, each with the reason. Only the
/// events a payment request can cause without a payer completing a payment are delivered for real, see
/// <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	/// <summary>The events the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[] { PaystackEventTypes.PaymentRequestPending };

	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();
		foreach (var type in LibraryEvents().Except(Delivered))
			reasons[type] = Reason(type);
		return reasons;
	}

	private static string Reason(string type)
	{
		if (type.StartsWith("charge.dispute", StringComparison.Ordinal))
			return "Disputes follow a payment that a payer made and then contested.";
		if (type.StartsWith("transfer", StringComparison.Ordinal) || type.StartsWith("dedicatedaccount", StringComparison.Ordinal)
			|| type.StartsWith("customeridentification", StringComparison.Ordinal))
			return "Needs a business account that is verified for the feature, which a test mode account does not have.";
		return "Follows a payment that a payer makes at the Paystack checkout, which only a browser completes.";
	}

	/// <summary>Every event constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryEvents() =>
		typeof(PaystackEventTypes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
