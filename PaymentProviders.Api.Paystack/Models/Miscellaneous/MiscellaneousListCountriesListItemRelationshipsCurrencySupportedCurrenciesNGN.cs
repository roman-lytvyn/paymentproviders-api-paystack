using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrenciesNGN
{
    [JsonProperty("bank")]
    public MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrenciesNGNBank? Bank { get; set; }
}
