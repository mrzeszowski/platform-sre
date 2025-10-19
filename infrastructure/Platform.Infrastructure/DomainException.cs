namespace Platform.Infrastructure;

public sealed class DomainException(string code) : Exception(code);