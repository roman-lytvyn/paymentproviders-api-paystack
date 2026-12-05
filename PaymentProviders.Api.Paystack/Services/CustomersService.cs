using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class CustomersService
{
    private readonly PaystackTransport _transport;

    internal CustomersService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Customers. List customers on your integration</summary>
    public Task<PaystackResponse<CustomerListResponse>> ListAsync(CustomersListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Customer. Create a customer on your integration</summary>
    public Task<PaystackResponse<CustomerCreateResponse>> CreateAsync(CustomerCreate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Customer. Get details of a customer on your integration.</summary>
    public Task<PaystackResponse<CustomerFetchResponse>> GetAsync(string code, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Get(code, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Customer. Update a customer's details on your integration</summary>
    public Task<PaystackResponse<CustomerUpdateResponse>> UpdateAsync(string code, CustomerUpdate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Update(code, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Set Risk Action. Set customer's risk action by whitelisting or blacklisting the customer</summary>
    public Task<PaystackResponse<CustomerWhitelistBlacklistResponse>> SetRiskActionAsync(CustomerRiskAction? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.SetRiskAction(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Validate Customer. Validate a customer's identity</summary>
    public Task<PaystackResponse<CustomerValidateResponse>> ValidateAsync(string code, CustomerValidate? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Validate(code, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Initialize Authorization. Initiate a request to create a reusable authorization code for recurring transactions</summary>
    public Task<PaystackResponse<CustomerAuthorizationInitializeResponse>> InitializeAuthorizationAsync(CustomerAuthorizationInitializeRequest request, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.InitializeAuthorization(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Verify Authorization. Check the status of an authorization request</summary>
    public Task<PaystackResponse<CustomerAuthorizationVerifyResponse>> VerifyAuthorizationAsync(string reference, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.VerifyAuthorization(reference, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Deactivate Authorization. Deactivate an authorization for any payment channel.</summary>
    public Task<PaystackResponse<CustomerDeactivateAuthorizationResponse>> DeactivateAuthorizationAsync(CustomerDeactivateAuthorization? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.DeactivateAuthorization(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Initialize Direct Debit. Initialize the process of linking an account to a customer for Direct Debit transactions</summary>
    public Task<PaystackResponse<CustomerInitializeDirectDebitResponse>> InitializeDirectDebitAsync(string id, CustomerInitializeDirectDebitRequest? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.InitializeDirectDebit(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Direct Debit Activation Charge. Trigger an activation charge on an inactive mandate on behalf of your customer</summary>
    public Task<PaystackResponse<CustomerDirectDebitActivationChargeResponse>> DirectDebitActivationChargeAsync(string id, CustomerDirectDebitActivationChargeRequest? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.DirectDebitActivationCharge(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Mandate Authorizations. Get the list of direct debit mandates associated with a customer</summary>
    public Task<PaystackResponse<CustomerFetchMandateAuthorizationsResponse>> GetMandateAuthorizationsAsync(string id, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.GetMandateAuthorizations(id, _transport.Headers(requestOptions), cancellationToken));
}
