using System.Net;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Paystack.Transport;

internal sealed partial class PaystackTransport
{
	public IDictionary<string, string> Headers(PaystackRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		if (requestOptions?.Authorization != null)
			headers["Authorization"] = requestOptions.Authorization;
		return headers;
	}

	private static PaystackError ParseError(string? body, HttpStatusCode status)
	{
		var json = ReadObject(body);
		if (json != null)
		{
			var error = new PaystackError
			{
				Message = Text(json["message"]),
				Type = Text(json["type"]),
				Code = Text(json["code"]),
				NextStep = Text((json["meta"] as JObject)?["nextStep"])
			};
			if (error.Message != null || error.Code != null)
				return error;
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static string? Text(JToken? token) => token?.Type == JTokenType.String ? (string?)token : null;

	private static PaystackError Unreadable(string message) => new() { Message = message };
}
