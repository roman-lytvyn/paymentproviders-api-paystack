using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class TransactionTotalsResponseData
{
    [JsonProperty("total_transactions")]
    public long? TotalTransactions { get; set; }

    [JsonProperty("total_volume")]
    public long? TotalVolume { get; set; }

    [JsonProperty("total_volume_by_currency")]
    public List<TransactionTotalVolumeByCurrencyArray>? TotalVolumeByCurrency { get; set; }

    [JsonProperty("pending_transfers")]
    public long? PendingTransfers { get; set; }

    [JsonProperty("pending_transfers_by_currency")]
    public List<TransactionPendingTransfersByCurrencyArray>? PendingTransfersByCurrency { get; set; }
}
