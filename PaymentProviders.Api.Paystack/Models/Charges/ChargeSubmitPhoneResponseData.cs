using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargeSubmitPhoneResponseData
{
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("transaction_date")]
    public string? TransactionDate { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }

    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }

    [JsonProperty("gateway_response")]
    public string? GatewayResponse { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("fees")]
    public long? Fees { get; set; }

    [JsonProperty("authorization")]
    public ChargeSubmitPhoneResponseDataAuthorization? Authorization { get; set; }

    [JsonProperty("customer")]
    public ChargeSubmitPhoneResponseDataCustomer? Customer { get; set; }

    [JsonProperty("display_text")]
    public string? DisplayText { get; set; }
}
