using PaymentProviders.Api.Paystack.Webhooks;

namespace PaymentProviders.Api.Paystack.IntegrationTests;

/// <summary>
/// Real webhooks Paystack sends for the payment requests the tests create. A webhook endpoint is registered for the
/// address of the webhook inbox, see <see cref="WebhookInbox"/>, and removed afterwards. Skipped when no inbox is
/// configured. Every delivery is checked against its signature as well as read.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private WebhookInbox _inbox = null!;
	private string? _endpoint;

	[SetUp]
	public async Task Register()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");
		_ = Api;
		_inbox = await WebhookInbox.ConnectAsync("paystack");
		_endpoint = Ok(await Api.WebhookEndpoints.CreateAsync(new WebhookEndpointCreateRequest
		{
			Name = Unique("inbox"),
			Url = _inbox.Url,
			Events = WebhookLimits.Delivered.ToList(),
			Enabled = true
		})).Data!.WebhookUrlCode;
	}

	[TearDown]
	public async Task Unregister()
	{
		if (_endpoint != null)
			await Api.WebhookEndpoints.DeleteAsync(_endpoint);
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task FinalizedPaymentRequest_SendsPaymentRequestPending()
	{
		var customer = await CreateCustomerAsync();
		var request = Ok(await Api.PaymentRequests.CreateAsync(new PaymentRequestCreate
		{
			Customer = customer,
			Amount = 50000,
			Currency = "NGN",
			Description = Unique("request"),
			Draft = true
		}));
		var code = request.Data!.RequestCode!;
		Ok(await Api.PaymentRequests.FinalizeAsync(code));

		var delivery = await _inbox.WaitForAsync(candidate => Find(candidate.Text, code) != null, Delivery, $"{PaystackEventTypes.PaymentRequestPending} of {code}");

		var verifier = new PaystackWebhookVerifier(PaystackTestConfig.ApiKey!);
		var signature = delivery.Header("x-paystack-signature") ?? delivery.Header("paystack-signature");
		Assert.That(verifier.Verify(signature, delivery.Text), Is.True, "The signature of the delivery does not match.");
		Assert.That(Find(delivery.Text, code)!.Event, Is.EqualTo(PaystackEventTypes.PaymentRequestPending));
	}

	private static PaystackEvent? Find(string body, string requestCode)
	{
		try
		{
			var received = PaystackWebhookVerifier.Parse(body);
			return received.Data.PaymentRequest?.RequestCode == requestCode ? received : null;
		}
		catch (Exception ex) when (ex is Newtonsoft.Json.JsonException or ArgumentException)
		{
			return null;
		}
	}
}
