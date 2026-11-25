namespace TrackManagement.Domain.Common;

public enum ErrorType
{
    None = 0,

    /// <summary>Input is invalid or references data that does not exist. Maps to 400.</summary>
    Validation,

    /// <summary>The resource addressed by the request does not exist. Maps to 404.</summary>
    NotFound,

    /// <summary>The request clashes with existing data (duplicate ISRC, email, ...). Maps to 409.</summary>
    Conflict,

    /// <summary>The request is valid but breaks a business rule (e.g. invalid status change). Maps to 422.</summary>
    BusinessRule
}

/// <summary>An expected failure. <see cref="Code"/> is stable and machine-readable, e.g. "Track.NotFound".</summary>
public sealed record Error(string Code, string Description, ErrorType Type)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);

    public static Error Validation(string code, string description) => new(code, description, ErrorType.Validation);
    public static Error NotFound(string code, string description) => new(code, description, ErrorType.NotFound);
    public static Error Conflict(string code, string description) => new(code, description, ErrorType.Conflict);
    public static Error BusinessRule(string code, string description) => new(code, description, ErrorType.BusinessRule);
}
