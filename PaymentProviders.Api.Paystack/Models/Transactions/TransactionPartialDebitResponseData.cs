using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionPartialDebitResponseData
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
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Message { get; set; }

    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("ip_address")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? IpAddress { get; set; }

    [JsonProperty("log")]
    public TransactionPartialDebitResponseDataLog? Log { get; set; }

    [JsonProperty("fees")]
    public long? Fees { get; set; }

    [JsonProperty("authorization")]
    public TransactionPartialDebitResponseDataAuthorization? Authorization { get; set; }

    [JsonProperty("customer")]
    public TransactionPartialDebitResponseDataCustomer? Customer { get; set; }

    [JsonProperty("plan")]
    public long? Plan { get; set; }

    [JsonProperty("requested_amount")]
    public long? RequestedAmount { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }
}
