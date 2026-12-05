using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrenciesUSD
{
    [JsonProperty("bank")]
    public MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrenciesUSDBank? Bank { get; set; }
}
