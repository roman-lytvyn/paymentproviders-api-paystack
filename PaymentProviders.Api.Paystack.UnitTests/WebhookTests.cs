using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Paystack.Webhooks;

namespace PaymentProviders.Api.Paystack.UnitTests;

public class WebhookTests
{
	private const string Body = """{"event":"charge.success","data":{"reference":"ref_1","amount":500000}}""";

	private static string Sign(string secret, string content)
	{
		using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(secret));
		return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(content))).ToLowerInvariant();
	}

	private static string Timestamped(string secret, DateTimeOffset time) =>
		$"t={time.ToUnixTimeSeconds()},v1=kid_1:{Sign(secret, $"{time.ToUnixTimeSeconds()}.{Body}")}";

	[Test]
	public void AcceptsTheSignatureOfTheBody()
	{
		var verifier = new PaystackWebhookVerifier("test-key");

		Assert.That(verifier.Verify(Sign("test-key", Body), Body), Is.True);
	}

	[Test]
	public void RefusesAnotherKeyOrAChangedBody()
	{
		var verifier = new PaystackWebhookVerifier("test-key");

		Assert.That(verifier.Verify(Sign("other-key", Body), Body), Is.False);
		Assert.That(verifier.Verify(Sign("test-key", Body), Body + " "), Is.False);
		Assert.That(verifier.Verify(null, Body), Is.False);
		Assert.That(verifier.Verify(Sign("test-key", Body), null), Is.False);
	}

	[Test]
	public void AcceptsATimestampedSignatureOfAnyActiveSecret()
	{
		var verifier = new PaystackWebhookVerifier("new-secret", "old-secret");

		Assert.That(verifier.Verify(Timestamped("old-secret", DateTimeOffset.UtcNow), Body), Is.True);
		Assert.That(verifier.Verify(Timestamped("other-secret", DateTimeOffset.UtcNow), Body), Is.False);
	}

	[Test]
	public void RefusesAnOldTimestamp()
	{
		var verifier = new PaystackWebhookVerifier("new-secret");
		var header = Timestamped("new-secret", DateTimeOffset.UtcNow.AddMinutes(-10));

		Assert.That(verifier.Verify(header, Body), Is.False);

		verifier.Tolerance = TimeSpan.FromHours(1);
		Assert.That(verifier.Verify(header, Body), Is.True);
	}

	[Test]
	public void ReadsTheEvent()
	{
		var notification = PaystackWebhookVerifier.Parse(Body);

		Assert.That(notification.Event, Is.EqualTo(PaystackEventTypes.ChargeSuccess));
		Assert.That((long?)notification.ReadData<JObject>()!["amount"], Is.EqualTo(500000));
	}

	[Test]
	public void NeedsASecret()
	{
		Assert.Throws<ArgumentException>(() => new PaystackWebhookVerifier(""));
	}
}
