using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeListTransactionResponseDataTransactionLog
{
    [JsonProperty("start_time")]
    public long? StartTime { get; set; }

    [JsonProperty("time_spent")]
    public long? TimeSpent { get; set; }

    [JsonProperty("attempts")]
    public long? Attempts { get; set; }

    [JsonProperty("errors")]
    public long? Errors { get; set; }

    [JsonProperty("success")]
    public bool? Success { get; set; }

    [JsonProperty("mobile")]
    public bool? Mobile { get; set; }

    [JsonProperty("input")]
    public List<dynamic>? Input { get; set; }

    [JsonProperty("history")]
    public List<DisputeListTransactionResponseDataTransactionLogHistoryItem>? History { get; set; }
}
