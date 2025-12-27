namespace Application.Exceptions;

/// <summary>
/// Base exception for application-related errors
/// </summary>
public abstract class ApplicationException : Exception
{
    protected ApplicationException(string message) : base(message) { }

    protected ApplicationException(string message, Exception innerException) : base(message, innerException) { }
}

