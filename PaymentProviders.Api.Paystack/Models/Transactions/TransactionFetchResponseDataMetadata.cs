using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionFetchResponseDataMetadata
{
    [JsonProperty("custom_fields")]
    public List<MetadataCustomFieldsArray>? CustomFields { get; set; }
}
