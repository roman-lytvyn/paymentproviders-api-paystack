using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class DedicatedNubanCreateResponseDataAssignment
{
    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("assignee_id")]
    public long? AssigneeId { get; set; }

    [JsonProperty("assignee_type")]
    public string? AssigneeType { get; set; }

    [JsonProperty("expired")]
    public bool? Expired { get; set; }

    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    [JsonProperty("assigned_at")]
    public string? AssignedAt { get; set; }

    [JsonProperty("expired_at")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? ExpiredAt { get; set; }
}
