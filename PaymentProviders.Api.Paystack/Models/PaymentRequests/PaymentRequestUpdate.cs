using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class PaymentRequestUpdate
{
    /// <summary>Customer id or code</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>Payment request amount. Only useful if line items and tax values are ignored. The endpoint will throw a friendly warning if neither is available.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Specify the currency of the invoice. Allowed values are NGN, GHS, ZAR and USD. Defaults to NGN</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>ISO 8601 representation of request due date</summary>
    [JsonProperty("due_date")]
    public string? DueDate { get; set; }

    /// <summary>A short description of the payment request</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Array of line items</summary>
    [JsonProperty("line_items", ItemConverterType = typeof(FreeFormMapConverter))]
    public List<Dictionary<string, string>>? LineItems { get; set; }

    /// <summary>Array of taxes</summary>
    [JsonProperty("tax", ItemConverterType = typeof(FreeFormMapConverter))]
    public List<Dictionary<string, string>>? Tax { get; set; }

    /// <summary>Indicates whether Paystack sends an email notification to customer. Defaults to true</summary>
    [JsonProperty("send_notification")]
    public bool? SendNotification { get; set; }

    /// <summary>Indicate if request should be saved as draft. Defaults to false and overrides send_notification</summary>
    [JsonProperty("draft")]
    public bool? Draft { get; set; }

    /// <summary>Set to true to create a draft invoice (adds an auto incrementing invoice number if none is provided) even if there are no line_items or tax passed</summary>
    [JsonProperty("has_invoice", ItemConverterType = typeof(FreeFormMapConverter))]
    public List<Dictionary<string, string>>? HasInvoice { get; set; }

    /// <summary>Numeric value of invoice. Invoice will start from 1 and auto increment from there. This field is to help override whatever value Paystack decides. Auto increment for subsequent invoices continue from this point.</summary>
    [JsonProperty("invoice_number")]
    public long? InvoiceNumber { get; set; }

    /// <summary>The split code of the transaction split.</summary>
    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }
}
