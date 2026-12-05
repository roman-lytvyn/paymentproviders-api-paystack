namespace PaymentProviders.Api.Paystack;

/// <summary>Headers of a single call.</summary>
public class PaystackRequestOptions
{
	/// <summary><c>Authorization</c> sent instead of the secret key of the client, as <c>Bearer SECRET_KEY</c>.</summary>
	public string? Authorization { get; set; }
}
