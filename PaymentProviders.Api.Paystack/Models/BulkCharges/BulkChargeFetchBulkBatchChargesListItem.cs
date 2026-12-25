using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class BulkChargeFetchBulkBatchChargesListItem
{
    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("bulkcharge")]
    public long? Bulkcharge { get; set; }

    [JsonProperty("customer")]
    public BulkChargeFetchBulkBatchChargesListItemCustomer? Customer { get; set; }

    [JsonProperty("authorization")]
    public BulkChargeFetchBulkBatchChargesListItemAuthorization? Authorization { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("at_least")]
    public long? AtLeast { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("metadata")]
    public BulkChargeFetchBulkBatchChargesListItemMetadata? Metadata { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("attempt_partial_debit")]
    public bool? AttemptPartialDebit { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
