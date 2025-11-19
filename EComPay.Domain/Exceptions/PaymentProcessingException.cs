
namespace EComPay.Domain.Exceptions
{
    public class PaymentProcessingException : BusinessRuleException
    {
        public PaymentProcessingException(string? reason = null)
            : base(reason ?? "An error occurred during the payment process.")
        {
        }
    }
}
