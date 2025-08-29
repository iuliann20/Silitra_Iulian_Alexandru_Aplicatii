namespace PaymentService.Domain.Contracts.Request
{

    public sealed class ConfirmPaymentRequest
    {
        public bool Succeed { get; set; } = true;
        public string? ProviderPaymentId { get; set; } 
        public string? FailureReason { get; set; }     
    }
}
