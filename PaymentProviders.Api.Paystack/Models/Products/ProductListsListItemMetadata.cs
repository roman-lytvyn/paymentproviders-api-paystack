using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class ProductListsListItemMetadata
{
    [JsonProperty("background_color")]
    public string? BackgroundColor { get; set; }
}
