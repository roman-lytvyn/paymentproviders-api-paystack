using PaymentProviders.Api.Paystack.Models;

namespace PaymentProviders.Api.Paystack.UnitTests;

public class RequestTests
{
	[Test]
	public async Task SendsTheBodyUnderPaystackNames()
	{
		var stub = new StubHandler();

		await stub.Client().Transactions.InitializeAsync(new TransactionInitialize
		{
			Email = "jane.doe@example.com",
			Amount = 500000,
			CallbackUrl = "https://example.com/thanks"
		});

		Assert.That(stub.Requests[0].RequestUri!.AbsoluteUri, Is.EqualTo("https://api.paystack.co/transaction/initialize"));
		Assert.That(stub.ContentTypes[0], Does.StartWith("application/json"));
		Assert.That(stub.Bodies[0], Is.EqualTo(
			"""{"email":"jane.doe@example.com","amount":500000,"callback_url":"https://example.com/thanks"}"""));
	}

	[Test]
	public async Task WritesTheFiltersOfAList()
	{
		var stub = new StubHandler();

		await stub.Client().Transactions.ListAsync(new TransactionsListOptions { PerPage = 20, Page = 2, Status = TransactionsListStatus.Success });

		var query = stub.Requests[0].RequestUri!.Query;
		Assert.That(query, Does.Contain("perPage=20"));
		Assert.That(query, Does.Contain("page=2"));
		Assert.That(query, Does.Contain("status=success"));
	}

	[Test]
	public async Task ReplacesTheAuthorizationOfASingleCall()
	{
		var stub = new StubHandler();

		await stub.Client().Balance.GetAsync(new PaystackRequestOptions { Authorization = "Bearer other-key" });

		Assert.That(stub.Requests[0].Headers.GetValues("Authorization"), Is.EqualTo(new[] { "Bearer other-key" }));
	}
}
