using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class VirtualTerminalDeleteSplitCode
{
    /// <summary>The split code to assign to the virtual terminal</summary>
    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }
}
