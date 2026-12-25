using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class SubscriptionCreateResponseData
{
    [JsonProperty("customer")]
    public long? Customer { get; set; }

    [JsonProperty("plan")]
    public long? Plan { get; set; }

    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("start")]
    public long? Start { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("authorization")]
    public long? Authorization { get; set; }

    [JsonProperty("invoice_limit")]
    public long? InvoiceLimit { get; set; }

    [JsonProperty("split_code")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SplitCode { get; set; }

    [JsonProperty("subscription_code")]
    public string? SubscriptionCode { get; set; }

    [JsonProperty("email_token")]
    public string? EmailToken { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("cancelledAt")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? CancelledAt { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("cron_expression")]
    public string? CronExpression { get; set; }

    [JsonProperty("next_payment_date")]
    public string? NextPaymentDate { get; set; }

    [JsonProperty("easy_cron_id")]
    public string? EasyCronId { get; set; }

    [JsonProperty("open_invoice")]
    public string? OpenInvoice { get; set; }

    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }
}
