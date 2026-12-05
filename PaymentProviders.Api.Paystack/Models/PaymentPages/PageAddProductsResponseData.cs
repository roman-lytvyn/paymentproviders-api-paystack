using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class PageAddProductsResponseData
{
    [JsonProperty("integration")]
    public long? Integration { get; set; }

    [JsonProperty("plan")]
    public object? Plan { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("description")]
    public object? Description { get; set; }

    [JsonProperty("amount")]
    public object? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("slug")]
    public string? Slug { get; set; }

    [JsonProperty("custom_fields")]
    public object? CustomFields { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("redirect_url")]
    public object? RedirectUrl { get; set; }

    [JsonProperty("success_message")]
    public object? SuccessMessage { get; set; }

    [JsonProperty("collect_phone")]
    public bool? CollectPhone { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("published")]
    public bool? Published { get; set; }

    [JsonProperty("migrate")]
    public bool? Migrate { get; set; }

    [JsonProperty("notification_email")]
    public object? NotificationEmail { get; set; }

    [JsonProperty("metadata")]
    public object? Metadata { get; set; }

    [JsonProperty("split_code")]
    public object? SplitCode { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("products")]
    public List<PageProductsArray>? Products { get; set; }
}
