using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class PageAddProductsResponseData
{
    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("plan")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Plan { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("description")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Description { get; set; }

    [JsonProperty("amount")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("slug")]
    public string? Slug { get; set; }

    [JsonProperty("custom_fields")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? CustomFields { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("redirect_url")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? RedirectUrl { get; set; }

    [JsonProperty("success_message")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SuccessMessage { get; set; }

    [JsonProperty("collect_phone")]
    public bool? CollectPhone { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("published")]
    public bool? Published { get; set; }

    [JsonProperty("migrate")]
    public bool? Migrate { get; set; }

    [JsonProperty("notification_email")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? NotificationEmail { get; set; }

    [JsonProperty("metadata")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Metadata { get; set; }

    [JsonProperty("split_code")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SplitCode { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("products")]
    public List<PageProductsArray>? Products { get; set; }
}
