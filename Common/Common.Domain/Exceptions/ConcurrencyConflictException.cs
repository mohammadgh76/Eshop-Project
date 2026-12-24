namespace Common.Domain.Exceptions
{
    public sealed class ConcurrencyConflictException : BaseDomainException
    {
        public ConcurrencyConflictException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}