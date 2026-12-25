using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class VirtualTerminalUpdateResponseData
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("paymentMethods", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? PaymentMethods { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("connect_account_id")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ConnectAccountId { get; set; }

    [JsonProperty("destinations")]
    public List<VirtualTerminalUpdateResponseDataDestinationsItem>? Destinations { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
