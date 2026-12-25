namespace PaymentProviders.Api.Paystack;

/// <summary>The error Paystack returned.</summary>
public class PaystackError
{
	/// <summary>What went wrong.</summary>
	public string? Message { get; set; }

	/// <summary>Kind of the error, such as <c>validation_error</c> or <c>processor_error</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The error code.</summary>
	public string? Code { get; set; }

	/// <summary>How Paystack suggests to resolve the error.</summary>
	public string? NextStep { get; set; }

	public override string ToString() => $"{Code} {Message} {NextStep}".Trim();
}
