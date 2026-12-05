namespace PaymentProviders.Api.Paystack.Models;

/// <summary>Customer’s mode of identity</summary>
public static class BankValidateRequestDocumentType
{
    public const string IdentityNumber = "identityNumber";

    public const string PassportNumber = "passportNumber";

    public const string BusinessRegistrationNumber = "businessRegistrationNumber";
}
