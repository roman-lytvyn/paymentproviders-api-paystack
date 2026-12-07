using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListCountriesListItemRelationshipsIntegrationFeature
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("data")]
    public List<dynamic>? Data { get; set; }
}
