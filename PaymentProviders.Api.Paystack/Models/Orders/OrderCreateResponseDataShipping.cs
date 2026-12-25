using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class OrderCreateResponseDataShipping
{
    [JsonProperty("customer")]
    public long? Customer { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("fees")]
    public long? Fees { get; set; }

    [JsonProperty("delivery_note")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? DeliveryNote { get; set; }

    [JsonProperty("street_line")]
    public string? StreetLine { get; set; }

    [JsonProperty("city")]
    public string? City { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("is_shipped")]
    public bool? IsShipped { get; set; }

    [JsonProperty("delivery_tracking_link")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? DeliveryTrackingLink { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }
}
