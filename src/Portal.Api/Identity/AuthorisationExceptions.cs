namespace Portal.Api.Identity;

/// <summary>SS-01: the request carries no authenticated session, or no AD account claim.</summary>
public sealed class UnauthenticatedCallerException : Exception
{
    public UnauthenticatedCallerException(string message) : base(message)
    {
    }
}

/// <summary>SS-02: the authenticated caller is not in the HR AD group.</summary>
public sealed class HrAuthorisationException : Exception
{
    public HrAuthorisationException(string message) : base(message)
    {
    }
}
