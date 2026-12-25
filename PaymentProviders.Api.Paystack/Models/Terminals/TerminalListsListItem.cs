using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TerminalListsListItem
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("serial_number")]
    public string? SerialNumber { get; set; }

    [JsonProperty("device_make")]
    public string? DeviceMake { get; set; }

    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("address")]
    public string? Address { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }
}
