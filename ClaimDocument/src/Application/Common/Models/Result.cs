namespace ClaimDocument.Application.Common.Models;

public class Result
{
    protected Result(bool succeeded, IEnumerable<string> errors)
    {
        Succeeded = succeeded;
        Errors = errors.ToArray();
    }

    public bool Succeeded { get; }

    public string[] Errors { get; }

    public static Result Success()
        => new(true, Array.Empty<string>());

    public static Result Failure(IEnumerable<string> errors)
        => new(false, errors);
}

public class Result<T> : Result
{
    private readonly T _value;

    protected Result(bool succeeded, T value, IEnumerable<string> errors)
        : base(succeeded, errors)
    {
        _value = value;
    }

    public T Value =>
        Succeeded
            ? _value!
            : throw new InvalidOperationException(
                "Cannot access Value when result is failure.");

    public static Result<T> Success(T value)
        => new(true, value, Array.Empty<string>());

    public static new Result<T> Failure(IEnumerable<string> errors)
        => new(false, default, errors);
}
