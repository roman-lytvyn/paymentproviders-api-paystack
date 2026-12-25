using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DedicatedNubanDeactivateResponseDataAssignment
{
    [JsonProperty("assignee_id")]
    public long? AssigneeId { get; set; }

    [JsonProperty("assignee_type")]
    public string? AssigneeType { get; set; }

    [JsonProperty("assigned_at")]
    public string? AssignedAt { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("account_type")]
    public string? AccountType { get; set; }
}
