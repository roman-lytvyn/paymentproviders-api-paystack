using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestCreateResponseData
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("due_date")]
    public string? DueDate { get; set; }

    [JsonProperty("has_invoice")]
    public bool? HasInvoice { get; set; }

    [JsonProperty("invoice_number")]
    public long? InvoiceNumber { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("line_items", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? LineItems { get; set; }

    [JsonProperty("tax", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Tax { get; set; }

    [JsonProperty("request_code")]
    public string? RequestCode { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("paid")]
    public bool? Paid { get; set; }

    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }

    [JsonProperty("notifications", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Notifications { get; set; }

    [JsonProperty("offline_reference")]
    public string? OfflineReference { get; set; }

    [JsonProperty("customer")]
    public long? Customer { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("discount")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Discount { get; set; }

    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }
}
