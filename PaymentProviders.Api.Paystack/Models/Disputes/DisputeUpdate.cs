using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeUpdate
{
    /// <summary>The amount to refund, in the subunit of your currency</summary>
    [JsonProperty("refund_amount")]
    public long? RefundAmount { get; set; }

    /// <summary>Filename of attachment returned via response from the Dispute upload URL</summary>
    [JsonProperty("uploaded_filename")]
    public string? UploadedFilename { get; set; }
}
