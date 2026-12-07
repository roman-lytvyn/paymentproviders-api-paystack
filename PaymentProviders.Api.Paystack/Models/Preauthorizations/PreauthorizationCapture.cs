using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PreauthorizationCapture
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("fees")]
    public long? Fees { get; set; }

    [JsonProperty("transaction_date")]
    public string? TransactionDate { get; set; }

    [JsonProperty("gateway_response")]
    public string? GatewayResponse { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("metadata")]
    public dynamic? Metadata { get; set; }

    [JsonProperty("authorization")]
    public dynamic? Authorization { get; set; }

    [JsonProperty("customer")]
    public dynamic? Customer { get; set; }

    [JsonProperty("ip_address")]
    public string? IpAddress { get; set; }

    [JsonProperty("log")]
    public dynamic? Log { get; set; }

    [JsonProperty("plan")]
    public dynamic? Plan { get; set; }
}
