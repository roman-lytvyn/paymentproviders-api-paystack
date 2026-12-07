using System.Net.Http.Headers;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack;

/// <summary>
/// Entry point of the Paystack API. Each resource is a property with its operations; every call returns a
/// <see cref="PaystackResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class PaystackApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Secret key and client options.</param>
	/// <param name="logger">Receives every request and response, including the secret key.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public PaystackApiClient(PaystackApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.SecretKey))
			throw new ArgumentException("SecretKey is required.", nameof(settings));

		var transportHandler = innerHandler ?? new HttpClientHandler();
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.paystack.co") };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Paystack", typeof(PaystackApiClient).Assembly.GetName().Version?.ToString(3)));
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.SecretKey);
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new PaystackTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client. A test secret key works in test mode, a live secret key moves real money.</summary>
	public static PaystackApiClient Create(string secretKey) => new(new PaystackApiSettings { SecretKey = secretKey });
}
