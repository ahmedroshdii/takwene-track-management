namespace TrackManagement.Api.Common;

public static class RateLimitPolicies
{
    /// <summary>Limits token requests per client IP to slow down password guessing.</summary>
    public const string Auth = "auth";
}
