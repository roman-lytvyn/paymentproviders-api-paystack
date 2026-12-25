using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListCountriesListItemRelationshipsIntegrationFeature
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("data", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Data { get; set; }
}
