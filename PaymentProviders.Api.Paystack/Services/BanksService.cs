using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack.Services;

public sealed partial class BanksService
{
    private readonly PaystackTransport _transport;

    internal BanksService(PaystackTransport transport) => _transport = transport;

    /// <summary>List Banks. List banks supported on Paystack</summary>
    public Task<PaystackResponse<MiscellaneousListBanksResponse>> ListAsync(BanksListOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BanksApi.List(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Resolve Account Number. Resolve an account number to confirm the name associated with it</summary>
    public Task<PaystackResponse<VerificationResolveAccountNumberResponse>> ResolveAccountNumberAsync(BanksResolveAccountNumberOptions? options = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BanksApi.ResolveAccountNumber(PaystackQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Validate Bank Account. Confirm the authenticity of a customer's account number before sending money</summary>
    public Task<PaystackResponse<VerificationValidateAccountResponse>> ValidateAccountNumberAsync(BankValidateRequest? request = null, PaystackRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BanksApi.ValidateAccountNumber(request, _transport.Headers(requestOptions), cancellationToken));
}
