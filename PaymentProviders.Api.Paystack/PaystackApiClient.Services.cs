using PaymentProviders.Api.Paystack.Services;
using PaymentProviders.Api.Paystack.Transport;

namespace PaymentProviders.Api.Paystack;

public sealed partial class PaystackApiClient
{
    public TransactionsService Transactions { get; private set; } = null!;

    public ChargesService Charges { get; private set; } = null!;

    public BulkChargesService BulkCharges { get; private set; } = null!;

    public SubaccountsService Subaccounts { get; private set; } = null!;

    public SplitsService Splits { get; private set; } = null!;

    public TerminalsService Terminals { get; private set; } = null!;

    public VirtualTerminalsService VirtualTerminals { get; private set; } = null!;

    public CustomersService Customers { get; private set; } = null!;

    public DirectDebitService DirectDebit { get; private set; } = null!;

    public DedicatedAccountsService DedicatedAccounts { get; private set; } = null!;

    public ApplePayService ApplePay { get; private set; } = null!;

    public PlansService Plans { get; private set; } = null!;

    public SubscriptionsService Subscriptions { get; private set; } = null!;

    public TransferRecipientsService TransferRecipients { get; private set; } = null!;

    public TransfersService Transfers { get; private set; } = null!;

    public BalanceService Balance { get; private set; } = null!;

    public PaymentRequestsService PaymentRequests { get; private set; } = null!;

    public ProductsService Products { get; private set; } = null!;

    public StorefrontsService Storefronts { get; private set; } = null!;

    public OrdersService Orders { get; private set; } = null!;

    public PaymentPagesService PaymentPages { get; private set; } = null!;

    public SettlementsService Settlements { get; private set; } = null!;

    public IntegrationService Integration { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public DisputesService Disputes { get; private set; } = null!;

    public BanksService Banks { get; private set; } = null!;

    public MiscellaneousService Miscellaneous { get; private set; } = null!;

    public PreauthorizationsService Preauthorizations { get; private set; } = null!;

    public CapitecPayService CapitecPay { get; private set; } = null!;

    public WebhookEndpointsService WebhookEndpoints { get; private set; } = null!;

    public WebhookEventsService WebhookEvents { get; private set; } = null!;

    private void CreateServices(PaystackTransport transport)
    {
        Transactions = new TransactionsService(transport);
        Charges = new ChargesService(transport);
        BulkCharges = new BulkChargesService(transport);
        Subaccounts = new SubaccountsService(transport);
        Splits = new SplitsService(transport);
        Terminals = new TerminalsService(transport);
        VirtualTerminals = new VirtualTerminalsService(transport);
        Customers = new CustomersService(transport);
        DirectDebit = new DirectDebitService(transport);
        DedicatedAccounts = new DedicatedAccountsService(transport);
        ApplePay = new ApplePayService(transport);
        Plans = new PlansService(transport);
        Subscriptions = new SubscriptionsService(transport);
        TransferRecipients = new TransferRecipientsService(transport);
        Transfers = new TransfersService(transport);
        Balance = new BalanceService(transport);
        PaymentRequests = new PaymentRequestsService(transport);
        Products = new ProductsService(transport);
        Storefronts = new StorefrontsService(transport);
        Orders = new OrdersService(transport);
        PaymentPages = new PaymentPagesService(transport);
        Settlements = new SettlementsService(transport);
        Integration = new IntegrationService(transport);
        Refunds = new RefundsService(transport);
        Disputes = new DisputesService(transport);
        Banks = new BanksService(transport);
        Miscellaneous = new MiscellaneousService(transport);
        Preauthorizations = new PreauthorizationsService(transport);
        CapitecPay = new CapitecPayService(transport);
        WebhookEndpoints = new WebhookEndpointsService(transport);
        WebhookEvents = new WebhookEventsService(transport);
    }
}
