using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class DisputeListItemTransactionMetadata
{
    [JsonProperty("custom_fields")]
    public List<MetadataCustomFieldsArray>? CustomFields { get; set; }
}
