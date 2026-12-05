namespace PaymentProviders.Api.Paystack.Webhooks;

/// <summary>Types of the events Paystack sends.</summary>
public static class PaystackEventTypes
{
	public const string ChargeSuccess = "charge.success";
	public const string ChargeFailed = "charge.failed";
	public const string ChargeDisputeCreate = "charge.dispute.create";
	public const string ChargeDisputeRemind = "charge.dispute.remind";
	public const string ChargeDisputeResolve = "charge.dispute.resolve";
	public const string BankTransferRejected = "bank.transfer.rejected";
	public const string CustomerIdentificationSuccess = "customeridentification.success";
	public const string CustomerIdentificationFailed = "customeridentification.failed";
	public const string DedicatedAccountAssignSuccess = "dedicatedaccount.assign.success";
	public const string DedicatedAccountAssignFailed = "dedicatedaccount.assign.failed";
	public const string DirectDebitAuthorizationCreated = "direct_debit.authorization.created";
	public const string DirectDebitAuthorizationActive = "direct_debit.authorization.active";
	public const string InvoiceCreate = "invoice.create";
	public const string InvoiceUpdate = "invoice.update";
	public const string InvoicePaymentFailed = "invoice.payment_failed";
	public const string PaymentRequestPending = "paymentrequest.pending";
	public const string PaymentRequestSuccess = "paymentrequest.success";
	public const string PreauthorizationReserveSuccess = "preauthorization.reserve.success";
	public const string PreauthorizationCaptureSuccess = "preauthorization.capture.success";
	public const string PreauthorizationCaptureFailed = "preauthorization.capture.failed";
	public const string PreauthorizationReleaseSuccess = "preauthorization.release.success";
	public const string PreauthorizationReleaseFailed = "preauthorization.release.failed";
	public const string RefundPending = "refund.pending";
	public const string RefundProcessing = "refund.processing";
	public const string RefundProcessed = "refund.processed";
	public const string RefundFailed = "refund.failed";
	public const string RefundNeedsAttention = "refund.needs-attention";
	public const string SubscriptionCreate = "subscription.create";
	public const string SubscriptionDisable = "subscription.disable";
	public const string SubscriptionNotRenew = "subscription.not_renew";
	public const string SubscriptionExpiringCards = "subscription.expiring_cards";
	public const string TransferSuccess = "transfer.success";
	public const string TransferFailed = "transfer.failed";
	public const string TransferReversed = "transfer.reversed";
	public const string ZeroChargeAuthorizationFailed = "zero_charge_authorization.failed";
}
