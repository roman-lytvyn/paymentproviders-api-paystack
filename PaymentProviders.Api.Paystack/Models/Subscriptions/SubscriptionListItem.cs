using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class SubscriptionListItem
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("start")]
    public long? Start { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("subscription_code")]
    public string? SubscriptionCode { get; set; }

    [JsonProperty("email_token")]
    public string? EmailToken { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("cron_expression")]
    public string? CronExpression { get; set; }

    [JsonProperty("next_payment_date")]
    public string? NextPaymentDate { get; set; }

    [JsonProperty("open_invoice")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? OpenInvoice { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("plan")]
    public SubscriptionListItemPlan? Plan { get; set; }

    [JsonProperty("authorization")]
    public SubscriptionListItemAuthorization? Authorization { get; set; }

    [JsonProperty("customer")]
    public SubscriptionListItemCustomer? Customer { get; set; }

    [JsonProperty("invoice_limit")]
    public long? InvoiceLimit { get; set; }

    [JsonProperty("split_code")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SplitCode { get; set; }

    [JsonProperty("payments_count")]
    public long? PaymentsCount { get; set; }

    [JsonProperty("most_recent_invoice")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? MostRecentInvoice { get; set; }

    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }
}
