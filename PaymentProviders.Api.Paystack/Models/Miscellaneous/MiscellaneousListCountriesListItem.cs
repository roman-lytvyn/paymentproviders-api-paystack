using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListCountriesListItem
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("active_for_dashboard_onboarding")]
    public bool? ActiveForDashboardOnboarding { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("iso_code")]
    public string? IsoCode { get; set; }

    [JsonProperty("default_currency_code")]
    public string? DefaultCurrencyCode { get; set; }

    [JsonProperty("integration_defaults")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? IntegrationDefaults { get; set; }

    [JsonProperty("calling_code")]
    public string? CallingCode { get; set; }

    [JsonProperty("pilot_mode")]
    public bool? PilotMode { get; set; }

    [JsonProperty("relationships")]
    public MiscellaneousListCountriesListItemRelationships? Relationships { get; set; }
}
