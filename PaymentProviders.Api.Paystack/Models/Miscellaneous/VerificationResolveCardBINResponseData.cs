using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class VerificationResolveCardBINResponseData
{
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    [JsonProperty("brand")]
    public string? Brand { get; set; }

    [JsonProperty("sub_brand")]
    public string? SubBrand { get; set; }

    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    [JsonProperty("country_name")]
    public string? CountryName { get; set; }

    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    [JsonProperty("bank")]
    public string? Bank { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("linked_bank_id")]
    public long? LinkedBankId { get; set; }
}
