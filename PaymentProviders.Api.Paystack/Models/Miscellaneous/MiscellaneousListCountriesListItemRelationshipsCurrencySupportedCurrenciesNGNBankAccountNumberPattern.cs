using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrenciesNGNBankAccountNumberPattern
{
    [JsonProperty("exact_match")]
    public bool? ExactMatch { get; set; }

    [JsonProperty("pattern")]
    public string? Pattern { get; set; }
}
