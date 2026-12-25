using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class RefundCreate
{
    /// <summary>The reference of a previosuly completed transaction</summary>
    [JsonProperty("transaction")]
    public string? Transaction { get; set; }

    /// <summary>Amount to be refunded to the customer. It cannot be more than the original transaction amount</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Three-letter ISO currency</summary>
    /// <seealso cref="RefundCreateCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Customer reason</summary>
    [JsonProperty("customer_note")]
    public string? CustomerNote { get; set; }

    /// <summary>Merchant reason</summary>
    [JsonProperty("merchant_note")]
    public string? MerchantNote { get; set; }
}
