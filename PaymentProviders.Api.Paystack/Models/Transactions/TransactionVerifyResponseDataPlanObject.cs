using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionVerifyResponseDataPlanObject
{
    [JsonProperty("id")]
    public long? Id { get; set; }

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

    [JsonProperty("send_invoices")]
    public bool? SendInvoices { get; set; }

    [JsonProperty("send_sms")]
    public bool? SendSms { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
