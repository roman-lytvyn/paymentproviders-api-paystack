using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListCountriesListItemRelationships
{
    [JsonProperty("currency")]
    public MiscellaneousListCountriesListItemRelationshipsCurrency? Currency { get; set; }

    [JsonProperty("integration_feature")]
    public MiscellaneousListCountriesListItemRelationshipsIntegrationFeature? IntegrationFeature { get; set; }

    [JsonProperty("integration_type")]
    public MiscellaneousListCountriesListItemRelationshipsIntegrationType? IntegrationType { get; set; }

    [JsonProperty("payment_method")]
    public MiscellaneousListCountriesListItemRelationshipsPaymentMethod? PaymentMethod { get; set; }
}
