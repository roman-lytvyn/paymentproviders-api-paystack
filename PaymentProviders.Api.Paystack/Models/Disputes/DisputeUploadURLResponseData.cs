using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeUploadURLResponseData
{
    [JsonProperty("signedUrl")]
    public string? SignedUrl { get; set; }

    [JsonProperty("fileName")]
    public string? FileName { get; set; }
}
