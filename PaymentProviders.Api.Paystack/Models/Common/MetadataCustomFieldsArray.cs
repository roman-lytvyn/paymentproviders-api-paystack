using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class MetadataCustomFieldsArray
{
    [JsonProperty("value")]
    public string? Value { get; set; }

    [JsonProperty("display_name")]
    public string? DisplayName { get; set; }

    [JsonProperty("variable_name")]
    public string? VariableName { get; set; }
}
