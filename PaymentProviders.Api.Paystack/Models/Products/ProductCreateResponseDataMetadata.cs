using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ProductCreateResponseDataMetadata
{
    [JsonProperty("background_color")]
    public string? BackgroundColor { get; set; }
}
