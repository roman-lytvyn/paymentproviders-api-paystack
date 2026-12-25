using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestVerifyResponseData
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("integration")]
    public PaymentRequestVerifyResponseDataIntegration? Integration { get; set; }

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
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Description { get; set; }

    [JsonProperty("pdf_url")]
    public string? PdfUrl { get; set; }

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

    [JsonProperty("paid_at")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? PaidAt { get; set; }

    [JsonProperty("metadata")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Metadata { get; set; }

    [JsonProperty("notifications")]
    public List<PaymentRequestNotificationsArray>? Notifications { get; set; }

    [JsonProperty("offline_reference")]
    public string? OfflineReference { get; set; }

    [JsonProperty("customer")]
    public PaymentRequestVerifyResponseDataCustomer? Customer { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("discount")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Discount { get; set; }

    [JsonProperty("split_code")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SplitCode { get; set; }

    [JsonProperty("pending_amount")]
    public long? PendingAmount { get; set; }
}
