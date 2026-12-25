namespace PaymentProviders.Api.Paystack.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call Paystack in test mode with a test secret key. They are skipped (not
/// failed) when no key is configured, see <see cref="PaystackTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static PaystackApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static PaystackApiClient Api
	{
		get
		{
			if (!PaystackTestConfig.IsComplete)
				Assert.Ignore("Set PAYSTACK_API_KEY (or PAYSTACK_KEY_FILE) to a Paystack test secret key to run the integration tests.");

			return _client ??= new PaystackApiClient(new PaystackApiSettings
			{
				SecretKey = PaystackTestConfig.ApiKey!,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless Paystack accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(PaystackResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Paystack refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(PaystackResponse response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(PaystackResponse response) =>
		$"{(int)response.StatusCode}: {response.Error?.Code} {response.Error?.Message}";

	/// <summary>A value that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>A new email address.</summary>
	protected static string UniqueEmail() => $"jane.doe.{Guid.NewGuid().ToString("N")[..8]}@example.com";

	/// <summary>Creates a customer and returns its code.</summary>
	protected static async Task<string> CreateCustomerAsync() =>
		Ok(await Api.Customers.CreateAsync(new CustomerCreate
		{
			Email = UniqueEmail(),
			FirstName = "Jane",
			LastName = "Doe"
		})).Data!.CustomerCode!;
}
