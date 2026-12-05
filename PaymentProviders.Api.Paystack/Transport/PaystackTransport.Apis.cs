using System;
using System.Net.Http;
using PaymentProviders.Api.Paystack.Services.Api;
using Refit;

namespace PaymentProviders.Api.Paystack.Transport;

internal sealed partial class PaystackTransport
{
    internal IPaystackTransactionsApi TransactionsApi { get; private set; } = null!;
    internal IPaystackChargesApi ChargesApi { get; private set; } = null!;
    internal IPaystackBulkChargesApi BulkChargesApi { get; private set; } = null!;
    internal IPaystackSubaccountsApi SubaccountsApi { get; private set; } = null!;
    internal IPaystackSplitsApi SplitsApi { get; private set; } = null!;
    internal IPaystackTerminalsApi TerminalsApi { get; private set; } = null!;
    internal IPaystackVirtualTerminalsApi VirtualTerminalsApi { get; private set; } = null!;
    internal IPaystackCustomersApi CustomersApi { get; private set; } = null!;
    internal IPaystackDirectDebitApi DirectDebitApi { get; private set; } = null!;
    internal IPaystackDedicatedAccountsApi DedicatedAccountsApi { get; private set; } = null!;
    internal IPaystackApplePayApi ApplePayApi { get; private set; } = null!;
    internal IPaystackPlansApi PlansApi { get; private set; } = null!;
    internal IPaystackSubscriptionsApi SubscriptionsApi { get; private set; } = null!;
    internal IPaystackTransferRecipientsApi TransferRecipientsApi { get; private set; } = null!;
    internal IPaystackTransfersApi TransfersApi { get; private set; } = null!;
    internal IPaystackBalanceApi BalanceApi { get; private set; } = null!;
    internal IPaystackPaymentRequestsApi PaymentRequestsApi { get; private set; } = null!;
    internal IPaystackProductsApi ProductsApi { get; private set; } = null!;
    internal IPaystackStorefrontsApi StorefrontsApi { get; private set; } = null!;
    internal IPaystackOrdersApi OrdersApi { get; private set; } = null!;
    internal IPaystackPaymentPagesApi PaymentPagesApi { get; private set; } = null!;
    internal IPaystackSettlementsApi SettlementsApi { get; private set; } = null!;
    internal IPaystackIntegrationApi IntegrationApi { get; private set; } = null!;
    internal IPaystackRefundsApi RefundsApi { get; private set; } = null!;
    internal IPaystackDisputesApi DisputesApi { get; private set; } = null!;
    internal IPaystackBanksApi BanksApi { get; private set; } = null!;
    internal IPaystackMiscellaneousApi MiscellaneousApi { get; private set; } = null!;
    internal IPaystackPreauthorizationsApi PreauthorizationsApi { get; private set; } = null!;
    internal IPaystackCapitecPayApi CapitecPayApi { get; private set; } = null!;
    internal IPaystackWebhookEndpointsApi WebhookEndpointsApi { get; private set; } = null!;
    internal IPaystackWebhookEventsApi WebhookEventsApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        TransactionsApi = RestService.For<IPaystackTransactionsApi>(client("default"), refitSettings);
        ChargesApi = RestService.For<IPaystackChargesApi>(client("default"), refitSettings);
        BulkChargesApi = RestService.For<IPaystackBulkChargesApi>(client("default"), refitSettings);
        SubaccountsApi = RestService.For<IPaystackSubaccountsApi>(client("default"), refitSettings);
        SplitsApi = RestService.For<IPaystackSplitsApi>(client("default"), refitSettings);
        TerminalsApi = RestService.For<IPaystackTerminalsApi>(client("default"), refitSettings);
        VirtualTerminalsApi = RestService.For<IPaystackVirtualTerminalsApi>(client("default"), refitSettings);
        CustomersApi = RestService.For<IPaystackCustomersApi>(client("default"), refitSettings);
        DirectDebitApi = RestService.For<IPaystackDirectDebitApi>(client("default"), refitSettings);
        DedicatedAccountsApi = RestService.For<IPaystackDedicatedAccountsApi>(client("default"), refitSettings);
        ApplePayApi = RestService.For<IPaystackApplePayApi>(client("default"), refitSettings);
        PlansApi = RestService.For<IPaystackPlansApi>(client("default"), refitSettings);
        SubscriptionsApi = RestService.For<IPaystackSubscriptionsApi>(client("default"), refitSettings);
        TransferRecipientsApi = RestService.For<IPaystackTransferRecipientsApi>(client("default"), refitSettings);
        TransfersApi = RestService.For<IPaystackTransfersApi>(client("default"), refitSettings);
        BalanceApi = RestService.For<IPaystackBalanceApi>(client("default"), refitSettings);
        PaymentRequestsApi = RestService.For<IPaystackPaymentRequestsApi>(client("default"), refitSettings);
        ProductsApi = RestService.For<IPaystackProductsApi>(client("default"), refitSettings);
        StorefrontsApi = RestService.For<IPaystackStorefrontsApi>(client("default"), refitSettings);
        OrdersApi = RestService.For<IPaystackOrdersApi>(client("default"), refitSettings);
        PaymentPagesApi = RestService.For<IPaystackPaymentPagesApi>(client("default"), refitSettings);
        SettlementsApi = RestService.For<IPaystackSettlementsApi>(client("default"), refitSettings);
        IntegrationApi = RestService.For<IPaystackIntegrationApi>(client("default"), refitSettings);
        RefundsApi = RestService.For<IPaystackRefundsApi>(client("default"), refitSettings);
        DisputesApi = RestService.For<IPaystackDisputesApi>(client("default"), refitSettings);
        BanksApi = RestService.For<IPaystackBanksApi>(client("default"), refitSettings);
        MiscellaneousApi = RestService.For<IPaystackMiscellaneousApi>(client("default"), refitSettings);
        PreauthorizationsApi = RestService.For<IPaystackPreauthorizationsApi>(client("default"), refitSettings);
        CapitecPayApi = RestService.For<IPaystackCapitecPayApi>(client("default"), refitSettings);
        WebhookEndpointsApi = RestService.For<IPaystackWebhookEndpointsApi>(client("default"), refitSettings);
        WebhookEventsApi = RestService.For<IPaystackWebhookEventsApi>(client("default"), refitSettings);
    }
}
