namespace PaymentProviders.Api.Paystack.UnitTests;

public static class TestClient
{
	public static PaystackApiClient Client(this StubHandler stub) =>
		new(new PaystackApiSettings { SecretKey = "test-key" }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.Authorization!.ToString(), Is.EqualTo("Bearer test-key"));
		Assert.That(request.RequestUri!.Host, Is.EqualTo("api.paystack.co"));
	}
}
