using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paystack.Models;

public class MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrenciesUSDBank
{
    [JsonProperty("bank_type")]
    public string? BankType { get; set; }

    [JsonProperty("required_fields")]
    public List<string>? RequiredFields { get; set; }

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
    public MiscellaneousListCountriesListItemRelationshipsCurrencySupportedCurrenciesUSDBankAccountNumberPattern? AccountNumberPattern { get; set; }

    [JsonProperty("documents")]
    public List<dynamic>? Documents { get; set; }

    [JsonProperty("notices")]
    public List<string>? Notices { get; set; }
}
