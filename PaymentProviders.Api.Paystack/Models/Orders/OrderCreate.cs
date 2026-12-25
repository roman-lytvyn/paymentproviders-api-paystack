using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class OrderCreate
{
    /// <summary>The email of the customer placing the order</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The customer's first name</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>The customer's last name</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>The customer's mobile number</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>Currency in which amount is set</summary>
    /// <seealso cref="OrderCreateCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("items")]
    public List<OrderItems>? Items { get; set; }

    /// <summary>The shipping details of the order</summary>
    [JsonProperty("shipping")]
    public OrderShipping? Shipping { get; set; }

    /// <summary>A flag to indicate if the order is for someone else</summary>
    [JsonProperty("is_gift")]
    public bool? IsGift { get; set; }

    /// <summary>A flag to indicate if the someone else should pay for the order</summary>
    [JsonProperty("pay_for_me")]
    public bool? PayForMe { get; set; }
}
