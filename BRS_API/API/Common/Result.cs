namespace BRS_API.Common;

public enum ErrorType
{
    Validation,
    NotFound,
    Unauthorized,
    Conflict,
    InternalError
}

public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public ErrorType? ErrorKind { get; }

    protected Result(bool isSuccess, string? error, ErrorType? errorKind)
    {
        IsSuccess = isSuccess;
        Error = error;
        ErrorKind = errorKind;
    }

    public static Result Success() => new(true, null, null);
    public static Result Failure(string error, ErrorType type) => new(false, error, type);
    public static Result<T> Success<T>(T value) => new(value, true, null, null);
    public static Result<T> Failure<T>(string error, ErrorType type) => new(default, false, error, type);
}

public class Result<T> : Result
{
    public T? Value { get; }

    internal Result(T? value, bool isSuccess, string? error, ErrorType? errorKind)
        : base(isSuccess, error, errorKind)
    {
        Value = value;
    }
}

public static class ResultExtensions
{
    public static IResult ToApiResult(this Result result)
    {
        if (result.IsSuccess)
            return Results.Ok();

        return result.ErrorKind switch
        {
            ErrorType.Validation => Results.BadRequest(new { error = result.Error }),
            ErrorType.NotFound => Results.NotFound(new { error = result.Error }),
            ErrorType.Unauthorized => Results.Unauthorized(),
            ErrorType.Conflict => Results.Conflict(new { error = result.Error }),
            ErrorType.InternalError => Results.Problem(result.Error),
            _ => Results.Problem(result.Error)
        };
    }

    public static IResult ToApiResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return Results.Ok(result.Value);

        return ((Result)result).ToApiResult();
    }

    public static Microsoft.AspNetCore.Mvc.IActionResult ToActionResult(this Result result)
    {
        if (result.IsSuccess)
            return new Microsoft.AspNetCore.Mvc.OkResult();

        return result.ErrorKind switch
        {
            ErrorType.Validation => new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new { error = result.Error }),
            ErrorType.NotFound => new Microsoft.AspNetCore.Mvc.NotFoundObjectResult(new { error = result.Error }),
            ErrorType.Unauthorized => new Microsoft.AspNetCore.Mvc.UnauthorizedResult(),
            ErrorType.Conflict => new Microsoft.AspNetCore.Mvc.ConflictObjectResult(new { error = result.Error }),
            ErrorType.InternalError => new Microsoft.AspNetCore.Mvc.ObjectResult(new { error = result.Error }) { StatusCode = 500 },
            _ => new Microsoft.AspNetCore.Mvc.ObjectResult(new { error = result.Error }) { StatusCode = 500 }
        };
    }

    public static Microsoft.AspNetCore.Mvc.IActionResult ToActionResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return new Microsoft.AspNetCore.Mvc.OkObjectResult(result.Value);

        return ((Result)result).ToActionResult();
    }
}
