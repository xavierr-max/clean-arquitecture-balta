using Balta.Domain.Shared.Exceptions;

namespace Balta.Domain.Accounts.ValueObjects.Exceptions;

public class InvalidLastNameLengthException(String message)
    : DomainException(message);