using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeResolve
{
    /// <summary>Dispute resolution. Accepted values, merchant-accepted, declined</summary>
    [JsonProperty("resolution")]
    public string? Resolution { get; set; }

    /// <summary>Reason for resolving</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>The amount to refund, in the subunit of your integration currency</summary>
    [JsonProperty("refund_amount")]
    public long? RefundAmount { get; set; }

    /// <summary>Filename of attachment returned via response from the Dispute upload URL</summary>
    [JsonProperty("uploaded_filename")]
    public string? UploadedFilename { get; set; }

    /// <summary>Evidence Id for fraud claims</summary>
    [JsonProperty("evidence")]
    public long? Evidence { get; set; }
}
