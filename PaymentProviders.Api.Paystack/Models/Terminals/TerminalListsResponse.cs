using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TerminalListsResponse
{
    [JsonProperty("status")]
    public bool? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public List<TerminalListsListItem>? Data { get; set; }

    [JsonProperty("meta")]
    public TerminalListsResponseMeta? Meta { get; set; }
}
