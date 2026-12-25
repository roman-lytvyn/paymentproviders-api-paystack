using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class PageCreate
{
    /// <summary>Name of page</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The description of the page</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Amount should be in kobo if currency is NGN, pesewas, if currency is GHS, and cents, if currency is ZAR</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The transaction currency. Defaults to your integration currency.</summary>
    /// <seealso cref="PageCreateCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>URL slug you would like to be associated with this page. Page will be accessible at <c>https://paystack.com/pay/[slug]</c></summary>
    [JsonProperty("slug")]
    public string? Slug { get; set; }

    /// <summary>The type of payment page to create. Defaults to <c>payment</c> if no type is specified.</summary>
    /// <seealso cref="PageCreateType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The ID of the plan to subscribe customers on this payment page to when <c>type</c> is set to <c>subscription</c>.</summary>
    [JsonProperty("plan")]
    public string? Plan { get; set; }

    /// <summary>Specifies whether to collect a fixed amount on the payment page. If true, <c>amount</c> must be passed.</summary>
    [JsonProperty("fixed_amount")]
    public bool? FixedAmount { get; set; }

    /// <summary>The split code of the transaction split. e.g. <c>SPL_98WF13Eb3w</c></summary>
    [JsonProperty("split_code")]
    public string? SplitCode { get; set; }

    /// <summary>JSON object of custom data</summary>
    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>If you would like Paystack to redirect to a URL upon successful payment, specify the URL here.</summary>
    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }

    /// <summary>A success message to display to the customer after a successful transaction</summary>
    [JsonProperty("success_message")]
    public string? SuccessMessage { get; set; }

    /// <summary>An email address that will receive transaction notifications for this payment page</summary>
    [JsonProperty("notification_email")]
    public string? NotificationEmail { get; set; }

    /// <summary>Specify whether to collect phone numbers on the payment page</summary>
    [JsonProperty("collect_phone")]
    public bool? CollectPhone { get; set; }

    /// <summary>If you would like to accept custom fields, specify them here.</summary>
    [JsonProperty("custom_fields", ItemConverterType = typeof(FreeFormMapConverter))]
    public List<Dictionary<string, string>>? CustomFields { get; set; }
}
