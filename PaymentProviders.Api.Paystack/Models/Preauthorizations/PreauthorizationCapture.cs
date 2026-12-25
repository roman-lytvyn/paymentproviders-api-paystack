using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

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
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Metadata { get; set; }

    [JsonProperty("authorization")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Authorization { get; set; }

    [JsonProperty("customer")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Customer { get; set; }

    [JsonProperty("ip_address")]
    public string? IpAddress { get; set; }

    [JsonProperty("log")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Log { get; set; }

    [JsonProperty("plan")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Plan { get; set; }
}
