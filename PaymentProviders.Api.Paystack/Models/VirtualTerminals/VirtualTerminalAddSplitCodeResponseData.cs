using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class VirtualTerminalAddSplitCodeResponseData
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("bearer_type")]
    public string? BearerType { get; set; }

    [JsonProperty("bearer_subaccount")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? BearerSubaccount { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("is_dynamic")]
    public bool? IsDynamic { get; set; }

    [JsonProperty("subaccounts")]
    public List<SplitSubaccountsArray>? Subaccounts { get; set; }

    [JsonProperty("total_subaccounts")]
    public long? TotalSubaccounts { get; set; }
}
