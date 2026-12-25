using System.Net;

namespace PaymentProviders.Api.Paystack.UnitTests;

public class ResponseTests
{
	[Test]
	public async Task ReadsTheResult()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"""
			{"status":true,"message":"Verification successful",
			 "data":{"id":1,"status":"success","reference":"ref_1","amount":500000,"paid_at":"2026-01-02T03:04:05.000Z"}}
			"""));

		var response = await stub.Client().Transactions.VerifyAsync("ref_1");

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.Value!.Status, Is.True);
		Assert.That(response.Value.Data!.Status, Is.EqualTo("success"));
		Assert.That(response.Value.Data.Amount, Is.EqualTo(500000));
	}

	[Test]
	public async Task ReportsTheErrorWithoutThrowing()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadRequest,
			"""
			{"status":false,"message":"Invalid amount","type":"validation_error","code":"invalid_params",
			 "meta":{"nextStep":"Provide all required params"}}
			"""));

		var response = await stub.Client().Transactions.VerifyAsync("ref_1");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Value, Is.Null);
		Assert.That(response.Error!.Type, Is.EqualTo("validation_error"));
		Assert.That(response.Error.ToString(), Is.EqualTo("invalid_params Invalid amount Provide all required params"));
	}

	[Test]
	public async Task KeepsTheTextOfAnUnexpectedError()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway) { Content = new StringContent("upstream") });

		var response = await stub.Client().Transactions.VerifyAsync("ref_1");

		Assert.That(response.Error!.Message, Is.EqualTo("upstream"));
	}
}
