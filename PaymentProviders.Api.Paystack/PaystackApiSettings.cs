namespace PaymentProviders.Api.Paystack;

/// <summary>Connection settings of a <see cref="PaystackApiClient"/>.</summary>
public class PaystackApiSettings
{
	/// <summary>Secret key, <c>sk_test_...</c> or <c>sk_live_...</c>.</summary>
	public string SecretKey { get; set; } = null!;

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
