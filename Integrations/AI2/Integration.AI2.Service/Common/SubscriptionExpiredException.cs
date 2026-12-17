namespace VatanAI.Integration.AI2.Service.Common
{
    public class SubscriptionExpiredException : Exception
    {
        public int ErrorCode { get; }

        public SubscriptionExpiredException()
            : base("Subscription has expired.")
        {
            ErrorCode = 1;
        }

        public SubscriptionExpiredException(string message)
            : base(message)
        {
            ErrorCode = 1;
        }

        public SubscriptionExpiredException(string message, int errorCode)
            : base(message)
        {
            ErrorCode = errorCode;
        }

        public SubscriptionExpiredException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
