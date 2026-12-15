namespace TaskManagement.Core.Common;

/// <summary>
/// Error ki qisam. API isay HTTP status code mein badalta hai:
/// NotFound = 404, Validation = 400, Conflict = 409, Unauthorized = 401, Forbidden = 403.
/// </summary>
public enum ServiceErrorType
{
    None,
    NotFound,
    Validation,
    Conflict,
    Unauthorized,
    Forbidden
}

/// <summary>
/// Service ka jawab ek "dabba" mein: ya to kamyabi (Data), ya error ka paigham.
/// Controller isay dekh kar sahi status code wapas karta hai.
/// </summary>
public class ServiceResult<T>
{
    public bool IsSuccess { get; private init; }
    public T? Data { get; private init; }
    public string? ErrorMessage { get; private init; }
    public ServiceErrorType ErrorType { get; private init; }

    public static ServiceResult<T> Success(T data) =>
        new() { IsSuccess = true, Data = data, ErrorType = ServiceErrorType.None };

    public static ServiceResult<T> NotFound(string message) => Fail(ServiceErrorType.NotFound, message);
    public static ServiceResult<T> Invalid(string message) => Fail(ServiceErrorType.Validation, message);
    public static ServiceResult<T> Conflict(string message) => Fail(ServiceErrorType.Conflict, message);
    public static ServiceResult<T> Unauthorized(string message) => Fail(ServiceErrorType.Unauthorized, message);
    public static ServiceResult<T> Forbidden(string message) => Fail(ServiceErrorType.Forbidden, message);

    private static ServiceResult<T> Fail(ServiceErrorType type, string message) =>
        new() { IsSuccess = false, ErrorMessage = message, ErrorType = type };
}
