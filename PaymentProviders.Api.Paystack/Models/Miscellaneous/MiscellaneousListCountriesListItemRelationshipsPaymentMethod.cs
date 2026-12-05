using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListCountriesListItemRelationshipsPaymentMethod
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("data")]
    public List<string>? Data { get; set; }
}
