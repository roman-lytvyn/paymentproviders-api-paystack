using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class BalanceFetchLedgerListItem
{
    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("balance")]
    public long? Balance { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("difference")]
    public long? Difference { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("model_responsible")]
    public string? ModelResponsible { get; set; }

    [JsonProperty("model_row")]
    public long? ModelRow { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
