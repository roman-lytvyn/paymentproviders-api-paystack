using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrencies
{
    [JsonProperty("NGN")]
    public MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrenciesNGN? NGN { get; set; }

    [JsonProperty("USD")]
    public MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrenciesUSD? USD { get; set; }
}
