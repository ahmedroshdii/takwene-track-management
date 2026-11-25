namespace TrackManagement.Domain.Exceptions;

/// <summary>
/// Thrown when a business rule is violated. The API layer maps it to a 4xx response.
/// </summary>
public abstract class TrackManagementException(string message) : Exception(message);
