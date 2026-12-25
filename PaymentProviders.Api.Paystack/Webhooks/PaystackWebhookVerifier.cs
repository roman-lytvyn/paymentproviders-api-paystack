using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Webhooks;

/// <summary>
/// Checks that a webhook comes from Paystack. Both signatures of Paystack are understood: <c>x-paystack-signature</c>,
/// the HMAC-SHA512 of the body keyed with the secret key, and <c>paystack-signature</c>, which also signs the time
/// of sending and is keyed with a webhook secret (<c>whsec_...</c>).
/// </summary>
public class PaystackWebhookVerifier
{
	private readonly byte[][] _keys;

	/// <param name="secrets">The secret key or webhook secrets to accept, for example the old and the new one.</param>
	public PaystackWebhookVerifier(params string[] secrets)
	{
		if (secrets == null || secrets.Length == 0 || secrets.Any(string.IsNullOrWhiteSpace))
			throw new ArgumentException("A secret is required.", nameof(secrets));

		_keys = secrets.Select(Encoding.UTF8.GetBytes).ToArray();
	}

	/// <summary>How far the time of a <c>paystack-signature</c> may be from the current time.</summary>
	public TimeSpan Tolerance { get; set; } = TimeSpan.FromMinutes(5);

	/// <param name="signature">Value of the <c>x-paystack-signature</c> or <c>paystack-signature</c> header.</param>
	/// <param name="body">The request body exactly as received.</param>
	public bool Verify(string? signature, string? body)
	{
		if (string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(body))
			return false;

		return signature!.IndexOf('=') < 0
			? Matches(body!, signature)
			: VerifyTimestamped(signature, body!);
	}

	/// <summary>Reads the event of a verified webhook.</summary>
	public static PaystackEvent Parse(string body) =>
		JsonConvert.DeserializeObject<PaystackEvent>(body, PaystackTransport.JsonSettings)
		?? throw new ArgumentException("The body holds no event.", nameof(body));

	// The header reads t=<unix time>,v1=<key id>:<hex>, with one v1 entry per active secret.
	private bool VerifyTimestamped(string header, string body)
	{
		string? time = null;
		var signatures = new List<string>();
		foreach (var part in header.Split(','))
		{
			var separator = part.IndexOf('=');
			if (separator < 0)
				continue;

			var name = part.Substring(0, separator).Trim();
			var value = part.Substring(separator + 1).Trim();
			if (name == "t")
			{
				if (time != null)
					return false;
				time = value;
			}
			else if (name == "v1" && value.IndexOf(':') >= 0)
				signatures.Add(value.Substring(value.IndexOf(':') + 1));
		}

		if (!long.TryParse(time, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
		    || Math.Abs((double)DateTimeOffset.UtcNow.ToUnixTimeSeconds() - seconds) > Tolerance.TotalSeconds)
			return false;

		return signatures.Any(signature => Matches($"{time}.{body}", signature));
	}

	private bool Matches(string signed, string signature)
	{
		var content = Encoding.UTF8.GetBytes(signed);
		var matched = false;
		foreach (var key in _keys)
		{
			using var hmac = new HMACSHA512(key);
			var expected = BitConverter.ToString(hmac.ComputeHash(content)).Replace("-", "").ToLowerInvariant();
			matched |= FixedTimeEquals(signature, expected);
		}

		return matched;
	}

	private static bool FixedTimeEquals(string left, string right)
	{
		if (left.Length != right.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < left.Length; i++)
			difference |= left[i] ^ right[i];
		return difference == 0;
	}
}
