using PaymentProviders.Api.Paystack.Webhooks;

namespace PaymentProviders.Api.Paystack.IntegrationTests;

/// <summary>Calls of the resources a test mode account can exercise without a payer completing a payment.</summary>
public class ResourceTests : TestsBase
{
	[Test]
	public async Task Transaction_CanBeInitializedVerifiedAndListed()
	{
		var reference = Unique("txn");
		var initialized = Ok(await Api.Transactions.InitializeAsync(new TransactionInitialize
		{
			Email = UniqueEmail(),
			Amount = 50000,
			Currency = "NGN",
			Reference = reference
		}));
		Assert.That(initialized.Data!.Reference, Is.EqualTo(reference));
		Assert.That(initialized.Data.AuthorizationUrl, Is.Not.Empty);

		Assert.That(Ok(await Api.Transactions.VerifyAsync(reference)).Data, Is.Not.Null);
		Assert.That(Ok(await Api.Transactions.ListAsync(new TransactionsListOptions { PerPage = 5 })).Data, Is.Not.Null);
		Ok(await Api.Transactions.TotalsAsync());
	}

	[Test]
	public async Task UnknownTransaction_IsRefused()
	{
		Refused(await Api.Transactions.VerifyAsync(Unique("missing")));
	}

	[Test]
	public async Task Customer_CanBeCreatedReadUpdatedAndListed()
	{
		var code = await CreateCustomerAsync();

		Assert.That(Ok(await Api.Customers.GetAsync(code)).Data!.CustomerCode, Is.EqualTo(code));
		Assert.That(Ok(await Api.Customers.UpdateAsync(code, new CustomerUpdate { FirstName = "Janet" })).Data!.FirstName, Is.EqualTo("Janet"));
		Ok(await Api.Customers.ListAsync(new CustomersListOptions { PerPage = "5" }));
	}

	[Test]
	public async Task Plan_CanBeCreatedReadUpdatedAndListed()
	{
		var created = Ok(await Api.Plans.CreateAsync(new PlanCreate
		{
			Name = Unique("plan"),
			Amount = 50000,
			Interval = "monthly",
			Currency = "NGN"
		}));
		var code = created.Data!.PlanCode!;

		Assert.That(Ok(await Api.Plans.GetAsync(code)).Data, Is.Not.Null);
		Ok(await Api.Plans.UpdateAsync(code, new PlanUpdate { Name = Unique("renamed") }));
		Assert.That(Ok(await Api.Plans.ListAsync(new PlansListOptions { PerPage = 5 })).Data, Is.Not.Null);
	}

	[Test]
	public async Task Product_CanBeCreatedReadUpdatedListedAndDeleted()
	{
		var created = Ok(await Api.Products.CreateAsync(new ProductCreate
		{
			Name = Unique("product"),
			Description = "Test product",
			Price = 50000,
			Currency = "NGN",
			Unlimited = true
		}));
		var id = created.Data!.Id!.Value.ToString();

		Assert.That(Ok(await Api.Products.GetAsync(id)).Data, Is.Not.Null);
		Ok(await Api.Products.UpdateAsync(id, new ProductUpdate { Description = "Updated" }));
		Ok(await Api.Products.ListAsync(new ProductsListOptions { PerPage = 5 }));

		var deleted = await Api.Products.DeleteAsync(id);
		Assert.That(deleted.IsSuccess, Is.True, Describe(deleted));
	}

	[Test]
	public async Task WebhookEndpoint_CanBeCreatedReadUpdatedPingedAndDeleted()
	{
		var created = Ok(await Api.WebhookEndpoints.CreateAsync(new WebhookEndpointCreateRequest
		{
			Name = Unique("hook"),
			Url = $"https://example.com/{Unique("hook")}",
			Events = new List<string> { PaystackEventTypes.ChargeSuccess },
			Enabled = true
		}));
		var code = created.Data!.WebhookUrlCode!;
		try
		{
			Assert.That(Ok(await Api.WebhookEndpoints.GetAsync(code)).Data, Is.Not.Null);
			Ok(await Api.WebhookEndpoints.UpdateAsync(code, new WebhookEndpointUpdateRequest { Enabled = false }));
			Ok(await Api.WebhookEndpoints.ListAsync());
			Ok(await Api.WebhookEndpoints.PingAsync(code));
		}
		finally
		{
			await Api.WebhookEndpoints.DeleteAsync(code);
		}
	}

	[Test]
	public async Task PaymentRequest_CanBeCreatedReadUpdatedFinalizedAndArchived()
	{
		var customer = await CreateCustomerAsync();
		var created = Ok(await Api.PaymentRequests.CreateAsync(new PaymentRequestCreate
		{
			Customer = customer,
			Amount = 50000,
			Currency = "NGN",
			Description = "Test request",
			Draft = true
		}));
		var code = created.Data!.RequestCode!;

		Assert.That(Ok(await Api.PaymentRequests.GetAsync(code)).Data, Is.Not.Null);
		Ok(await Api.PaymentRequests.UpdateAsync(code, new PaymentRequestUpdate { Description = "Updated" }));
		Ok(await Api.PaymentRequests.FinalizeAsync(code));
		Ok(await Api.PaymentRequests.VerifyAsync(code));
		Ok(await Api.PaymentRequests.TotalsAsync());
		Ok(await Api.PaymentRequests.ArchiveAsync(code));
	}

	[Test]
	public async Task ReferenceData_IsAnswered()
	{
		Ok(await Api.Balance.GetAsync());
		Ok(await Api.Banks.ListAsync());
		Ok(await Api.Miscellaneous.ListCountriesAsync());
		Ok(await Api.WebhookEndpoints.ListEventCatalogAsync());
		Ok(await Api.Integration.GetPaymentSessionTimeoutAsync());
	}

	[Test]
	public async Task Lists_AreAnsweredForAnAccountWithoutData()
	{
		Ok(await Api.Refunds.ListAsync());
		Ok(await Api.Disputes.ListAsync());
		Ok(await Api.Subaccounts.ListAsync());
		Ok(await Api.Splits.ListAsync());
		Ok(await Api.Subscriptions.ListAsync());
		Ok(await Api.TransferRecipients.ListAsync());
		Ok(await Api.Transfers.ListAsync());
		Ok(await Api.PaymentRequests.ListAsync());
		Ok(await Api.PaymentPages.ListAsync());
		Ok(await Api.BulkCharges.ListAsync());
	}
}
