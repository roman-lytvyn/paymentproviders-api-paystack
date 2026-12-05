namespace PaymentProviders.Api.Paystack;

/// <summary>The outcome of a Paystack call that answers with a body.</summary>
public class PaystackResponse<T> : PaystackResponse
{
	/// <summary>The parsed body of a successful call; empty when Paystack answered without one.</summary>
	public T? Value { get; set; }
}
