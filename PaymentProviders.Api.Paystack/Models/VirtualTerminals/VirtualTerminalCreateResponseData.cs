using System.Collections.Generic;
using Newtonsoft.Json;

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

    [JsonProperty("paymentMethods")]
    public List<dynamic>? PaymentMethods { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("metadata")]
    public dynamic? Metadata { get; set; }

    [JsonProperty("destinations")]
    public List<VirtualTerminalCreateResponseDataDestinationsItem>? Destinations { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
