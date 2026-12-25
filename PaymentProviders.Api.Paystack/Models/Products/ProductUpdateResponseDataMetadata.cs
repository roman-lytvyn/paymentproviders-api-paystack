using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ProductUpdateResponseDataMetadata
{
    [JsonProperty("background_color")]
    public string? BackgroundColor { get; set; }
}
