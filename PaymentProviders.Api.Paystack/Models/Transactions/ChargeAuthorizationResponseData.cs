using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class ChargeAuthorizationResponseData
{
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("transaction_date")]
    public string? TransactionDate { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("metadata")]
    public string? Metadata { get; set; }

    [JsonProperty("gateway_response")]
    public string? GatewayResponse { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("ip_address")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? IpAddress { get; set; }

    [JsonProperty("log")]
    public ChargeAuthorizationResponseDataLog? Log { get; set; }

    [JsonProperty("fees")]
    public long? Fees { get; set; }

    [JsonProperty("authorization")]
    public ChargeAuthorizationResponseDataAuthorization? Authorization { get; set; }

    [JsonProperty("customer")]
    public ChargeAuthorizationResponseDataCustomer? Customer { get; set; }

    [JsonProperty("plan")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Plan { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }
}
