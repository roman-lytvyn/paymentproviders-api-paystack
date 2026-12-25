using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class PlanListItem
{
    [JsonProperty("subscriptions", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Subscriptions { get; set; }

    [JsonProperty("pages", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Pages { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("plan_code")]
    public string? PlanCode { get; set; }

    [JsonProperty("description")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Description { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("interval")]
    public string? Interval { get; set; }

    [JsonProperty("invoice_limit")]
    public long? InvoiceLimit { get; set; }

    [JsonProperty("send_invoices")]
    public bool? SendInvoices { get; set; }

    [JsonProperty("send_sms")]
    public bool? SendSms { get; set; }

    [JsonProperty("hosted_page")]
    public bool? HostedPage { get; set; }

    [JsonProperty("hosted_page_url")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? HostedPageUrl { get; set; }

    [JsonProperty("hosted_page_summary")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? HostedPageSummary { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("migrate")]
    public bool? Migrate { get; set; }

    [JsonProperty("is_deleted")]
    public bool? IsDeleted { get; set; }

    [JsonProperty("is_archived")]
    public bool? IsArchived { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("total_subscriptions")]
    public long? TotalSubscriptions { get; set; }

    [JsonProperty("active_subscriptions")]
    public long? ActiveSubscriptions { get; set; }

    [JsonProperty("total_subscriptions_revenue")]
    public long? TotalSubscriptionsRevenue { get; set; }
}
