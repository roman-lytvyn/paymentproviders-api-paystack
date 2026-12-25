using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class DedicatedNubanFetchResponseData
{
    [JsonProperty("customer")]
    public DedicatedNubanFetchResponseDataCustomer? Customer { get; set; }

    [JsonProperty("bank")]
    public DedicatedNubanFetchResponseDataBank? Bank { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("split_config")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SplitConfig { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("assigned")]
    public bool? Assigned { get; set; }
}
