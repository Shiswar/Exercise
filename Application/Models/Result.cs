namespace Application;

// Result class to standardise the return types of handlers. Not too sure if Models folder is the right place
public class HandlerResult<T>
{
    public bool Success { get; }
    public string Error { get; }
    public T Value { get; }

    private HandlerResult(bool success, T value, string error)
    {
        Success = success;
        Value = value;
        Error = error;
    }

    public static HandlerResult<T> Ok(T value) => new HandlerResult<T>(true, value, null);
    public static HandlerResult<T> Fail(string error) => new HandlerResult<T>(false, default, error);
}
