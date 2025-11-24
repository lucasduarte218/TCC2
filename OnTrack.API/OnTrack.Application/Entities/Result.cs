namespace OnTrack.Application.Entities;

public class Result
{
    public virtual bool IsSuccess { get; init; } = false;
    public virtual string Message { get; init; } = null!;
    public virtual ResultErrorType? ErrorType { get; init; }

    public static Result Success(string message)
    {
        return new Result
        {
            IsSuccess = true,
            Message = message,
            ErrorType = null
        };
    }

    public static Result Failure(string errorMessage, ResultErrorType errorType)
    {
        return new Result
        {
            IsSuccess = false,
            Message = errorMessage,
            ErrorType = errorType
        };
    }

}

public class Result<T> : Result
{
    public T? Data { get; }


    private Result(string message, T value)
    {
        IsSuccess = true;
        Message = message;
        Data = value;
        ErrorType = null;
    }

    private Result(string errorMessage, ResultErrorType errorType)
    {
        IsSuccess = false;
        Message = errorMessage;
        ErrorType = errorType;
    }

    public static Result<TType> Success<TType>(string message, TType value) => new(message, value);

    public new static Result<T> Failure(string errorMessage, ResultErrorType errorType) => new(errorMessage, errorType);
}