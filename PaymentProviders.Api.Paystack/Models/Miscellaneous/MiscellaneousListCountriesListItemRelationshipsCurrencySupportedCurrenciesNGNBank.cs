using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrenciesNGNBank
{
    [JsonProperty("bank_type")]
    public string? BankType { get; set; }

    [JsonProperty("branch_code")]
    public bool? BranchCode { get; set; }

    [JsonProperty("branch_code_type")]
    public string? BranchCodeType { get; set; }

    [JsonProperty("account_name")]
    public bool? AccountName { get; set; }

    [JsonProperty("account_verification_required")]
    public bool? AccountVerificationRequired { get; set; }

    [JsonProperty("account_number_label")]
    public string? AccountNumberLabel { get; set; }

    [JsonProperty("account_number_pattern")]
    public MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrenciesNGNBankAccountNumberPattern? AccountNumberPattern { get; set; }

    [JsonProperty("documents", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Documents { get; set; }

    [JsonProperty("show_account_number_tooltip")]
    public bool? ShowAccountNumberTooltip { get; set; }
}
