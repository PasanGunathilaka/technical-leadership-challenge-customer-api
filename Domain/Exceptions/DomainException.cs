namespace CustomerAPI.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}

public sealed class CustomerNotFoundException : DomainException
{
    public CustomerNotFoundException(Guid id)
        : base($"Customer with ID '{id}' was not found.") { }
}

public sealed class CustomerEmailAlreadyExistsException : DomainException
{
    public CustomerEmailAlreadyExistsException(string email)
        : base($"A customer with email '{email}' already exists.") { }
}
