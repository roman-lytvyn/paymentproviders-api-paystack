using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ProductFetchResponseDataMetadata
{
    [JsonProperty("background_color")]
    public string? BackgroundColor { get; set; }
}
