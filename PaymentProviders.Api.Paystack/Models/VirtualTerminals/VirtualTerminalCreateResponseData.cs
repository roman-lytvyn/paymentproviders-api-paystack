using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class VirtualTerminalCreateResponseData
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("paymentMethods", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? PaymentMethods { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("metadata")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Metadata { get; set; }

    [JsonProperty("destinations")]
    public List<VirtualTerminalCreateResponseDataDestinationsItem>? Destinations { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
