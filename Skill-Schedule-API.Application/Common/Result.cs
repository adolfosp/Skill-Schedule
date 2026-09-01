namespace SkillScheduleAPI.Application.Common;

public sealed record Result
{
    public bool IsSuccess { get; }
    public string? Message { get; }
    public object? Data { get; }

    private Result(bool isSuccess, string? message, object? data)
    {
        IsSuccess = isSuccess;
        Message = message;
        Data = data;
    }

    public static Result Success(string? message = null, object? data = null)
    {
        return new Result(isSuccess: true, message: message, data: data);
    }

    public static Result Failure(string message, object data = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        return new Result(isSuccess: false, message: message, data: data);
    }
}
