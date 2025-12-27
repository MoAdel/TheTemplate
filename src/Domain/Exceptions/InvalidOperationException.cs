namespace Domain.Exceptions;

/// <summary>
/// Exception thrown when an invalid domain operation is attempted
/// </summary>
public class InvalidDomainOperationException : DomainException
{
    public InvalidDomainOperationException(string message) : base(message) { }

    public InvalidDomainOperationException(string message, Exception innerException) 
        : base(message, innerException) { }
}

