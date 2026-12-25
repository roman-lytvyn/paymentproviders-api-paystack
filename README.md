# Paystack API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fpaystack?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/paystack/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fpaystack?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/paystack/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fpaystack%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/paystack/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Paystack)](https://www.nuget.org/packages/PaymentProviders.Api.Paystack)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Paystack)](https://www.nuget.org/packages/PaymentProviders.Api.Paystack)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/paystack/-/blob/main/LICENSE)

A typed client for the [Paystack API](https://paystack.com/docs/api/): transactions, charges and refunds, customers
and saved cards, plans and subscriptions, transfers and recipients, settlements, splits and subaccounts, disputes,
terminals, payment pages and webhooks.

- **One secret key.** Give it your secret key and call the API.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Paystack's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Paystack
```

## Quick start

1. Sign in to the [Paystack Dashboard](https://dashboard.paystack.com/) and switch to Test mode.
2. Open Settings > API Keys & Webhooks and copy the secret key (`sk_test_...` or `sk_live_...`). See
   [Authentication](https://paystack.com/docs/api/authentication/).
3. Start a payment. Amounts are in the smallest unit of the currency, such as kobo or cents:

```csharp
using PaymentProviders.Api.Paystack;
using PaymentProviders.Api.Paystack.Models;

var paystack = PaystackApiClient.Create(secretKey);

var payment = await paystack.Transactions.InitializeAsync(new TransactionInitialize
{
    Email = "jane.doe@example.com",
    Amount = 500000
});

if (payment.IsSuccess)
    Console.WriteLine($"Send the buyer to {payment.Value!.Data!.AuthorizationUrl}");
```

The secret key decides between test and live mode: a test key works with test data only.

## Common tasks

### Check whether a payment succeeded

```csharp
var payment = await paystack.Transactions.VerifyAsync(reference);

if (payment.Value?.Data?.Status == "success")
    Console.WriteLine($"Paid {payment.Value.Data.Amount} {payment.Value.Data.Currency}");
```

### Charge a saved card again

A successful payment carries an authorization. When it is reusable, keep its code and the customer's email.

```csharp
var charge = await paystack.Transactions.ChargeAuthorizationAsync(new TransactionChargeAuthorization
{
    AuthorizationCode = authorizationCode,
    Email = "jane.doe@example.com",
    Amount = 500000
});
```

### Refund a payment

```csharp
// leave Amount out to refund the whole payment
var refund = await paystack.Refunds.CreateAsync(new RefundCreate { Transaction = reference, Amount = 100000 });
```

### Send money to a bank account

```csharp
var recipient = await paystack.TransferRecipients.CreateAsync(new TransferRecipientCreate
{
    Type = TransferRecipientCreateType.Nuban,
    Name = "Jane Doe",
    AccountNumber = accountNumber,
    BankCode = bankCode,
    Currency = "NGN"
});

var transfer = await paystack.Transfers.InitiateAsync(new TransferInitiate
{
    Source = "balance",
    Amount = 100000,
    Recipient = recipient.Value!.Data!.RecipientCode,
    Reference = reference
});
```

### Subscribe a customer to a plan

```csharp
var subscription = await paystack.Subscriptions.CreateAsync(new SubscriptionCreate
{
    Customer = customerCode,
    Plan = planCode
});
```

### Go through a list page by page

```csharp
var options = new TransactionsListOptions { Page = 1, PerPage = 50 };
while (true)
{
    var page = await paystack.Transactions.ListAsync(options);
    if (!page.IsSuccess || page.Value!.Data?.Count is null or 0)
        break;

    foreach (var transaction in page.Value.Data)
        Console.WriteLine($"{transaction.Reference} {transaction.Status}");

    options.Page++;
}
```

## Handling responses

Calls return `PaystackResponse<T>`, or `PaystackResponse` when Paystack answers without a body.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Paystack accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what Paystack reported, `null` when the call succeeded |

`Value` has the shape of Paystack's answers: `Status`, `Message`, `Data` and, for lists, `Meta`.

`IsSuccess` says that Paystack accepted the request, not that money moved: check the status inside `Data`.

```csharp
var response = await paystack.Transactions.VerifyAsync(reference);

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error!.Code} {response.Error.Message} {response.Error.NextStep}");
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var payment = await paystack.Transactions.VerifyAsync(reference, cancellationToken: timeout.Token);
```

The request timeout is a setting. The third argument of the constructor takes your own `HttpMessageHandler`, for
example for a proxy:

```csharp
var paystack = new PaystackApiClient(new PaystackApiSettings
{
    SecretKey = secretKey,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

Set your webhook URL in the Paystack Dashboard and check the signature on the **raw** request body before trusting a
notification:

```csharp
using PaymentProviders.Api.Paystack.Models;
using PaymentProviders.Api.Paystack.Webhooks;

var verifier = new PaystackWebhookVerifier(secretKey);

app.MapPost("/paystack/events", async (HttpRequest request) =>
{
    var body = await new StreamReader(request.Body).ReadToEndAsync();

    if (!verifier.Verify(request.Headers["x-paystack-signature"], body))
        return Results.BadRequest();

    var notification = PaystackWebhookVerifier.Parse(body);

    if (notification.Event == PaystackEventTypes.ChargeSuccess)
    {
        var payment = notification.ReadData<TransactionVerifyResponseData>();
        // handle the payment
    }

    return Results.Ok();
});
```

Webhook endpoints created with `WebhookEndpoints.CreateAsync` sign with a `paystack-signature` header and their own
secret. Pass that secret to the verifier and the header to `Verify`. A notification whose timestamp is more than five
minutes away from the current time is refused; `PaystackWebhookVerifier.Tolerance` changes that.

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var paystack = new PaystackApiClient(new PaystackApiSettings { SecretKey = secretKey }, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your secret key and personal data. Do not write them to logs as they are.

## Running the tests

The unit tests need no Paystack account:

```
dotnet test PaymentProviders.Api.Paystack.UnitTests
```

The integration tests call Paystack in test mode with a test secret key. Provide it through the PAYSTACK_API_KEY
environment variable (or a JSON file with an apiKey member, named by PAYSTACK_KEY_FILE) and run:

```
dotnet test PaymentProviders.Api.Paystack.IntegrationTests
```

Without a key these tests are skipped. The webhook test additionally needs WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN: it
registers a webhook endpoint that points at a public inbox, finalizes a payment request, waits for the real delivery and
checks its signature.

Every endpoint of the client is called, or listed with the reason in SandboxLimits.cs; the run writes
`endpoints.txt`, which feeds the endpoints badge above. Webhook event types that a test cannot trigger are listed with
their reason in WebhookLimits.cs.

## Test coverage

The client is covered by unit tests only. Its endpoints were not exercised against a live sandbox, and receiving real
webhooks was not verified, because Paystack opens accounts only in African countries. Request and response models follow the provider's published API
specification, so expect to find differences when you run it against a real account, and please report them.

## License

[MIT](https://git.lytvyn.org/payments/api/paystack/-/blob/main/LICENSE)
