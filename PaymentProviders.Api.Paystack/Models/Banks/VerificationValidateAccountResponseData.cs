using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class VerificationValidateAccountResponseData
{
    [JsonProperty("verified")]
    public bool? Verified { get; set; }

    [JsonProperty("verificationMessage")]
    public string? VerificationMessage { get; set; }

    [JsonProperty("accountAcceptsDebits")]
    public bool? AccountAcceptsDebits { get; set; }

    [JsonProperty("accountAcceptsCredits")]
    public bool? AccountAcceptsCredits { get; set; }

    [JsonProperty("accountOpenForMoreThanThreeMonths")]
    public bool? AccountOpenForMoreThanThreeMonths { get; set; }

    [JsonProperty("accountHolderMatch")]
    public bool? AccountHolderMatch { get; set; }

    [JsonProperty("accountOpen")]
    public bool? AccountOpen { get; set; }
}
