namespace Skill_Schedule_API.Application.Common;

public sealed record Result
{
    public bool IsSuccess { get; }
    public string? Message { get; }

    private Result(bool isSuccess, string? message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }

    public static Result Success(string? message = null)
    {
        return new Result(true, message);
    }

    public static Result Failure(string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        return new Result(false, message);
    }
}
