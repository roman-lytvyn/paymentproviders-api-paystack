using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class VirtualTerminalListResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<VirtualTerminalListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public VirtualTerminalListResponseMeta? Meta { get; set; }
}
