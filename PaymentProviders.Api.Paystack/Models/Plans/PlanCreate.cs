using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PlanCreate
{
    /// <summary>Name of plan</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Amount should be in kobo if currency is NGN, pesewas, if currency is GHS, and cents, if currency is ZAR</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Payment interval</summary>
    /// <seealso cref="PlanCreateInterval"/>
    [JsonProperty("interval")]
    public string? Interval { get; set; }

    /// <summary>A description for this plan</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Set to false if you don't want invoices to be sent to your customers</summary>
    [JsonProperty("send_invoices")]
    public bool? SendInvoices { get; set; }

    /// <summary>Set to false if you don't want text messages to be sent to your customers</summary>
    [JsonProperty("send_sms")]
    public bool? SendSms { get; set; }

    /// <summary>Currency in which amount is set. Allowed values are NGN, GHS, ZAR or USD</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Number of invoices to raise during subscription to this plan. Can be overridden by specifying an invoice_limit while subscribing.</summary>
    [JsonProperty("invoice_limit")]
    public long? InvoiceLimit { get; set; }
}
