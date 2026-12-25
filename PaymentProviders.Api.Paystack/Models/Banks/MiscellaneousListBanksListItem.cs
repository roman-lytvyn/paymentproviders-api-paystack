using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListBanksListItem
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("slug")]
    public string? Slug { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("longcode")]
    public string? Longcode { get; set; }

    [JsonProperty("gateway")]
    public string? Gateway { get; set; }

    [JsonProperty("pay_with_bank")]
    public bool? PayWithBank { get; set; }

    [JsonProperty("supports_transfer")]
    public bool? SupportsTransfer { get; set; }

    [JsonProperty("available_for_direct_debit")]
    public bool? AvailableForDirectDebit { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("is_deleted")]
    public bool? IsDeleted { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
