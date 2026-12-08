namespace Blog.AppConfig.Errors;

public class ErrorHandlerOptions
{
    /// <summary>
    /// Map known exceptions to http status codes
    /// </summary>
    public IDictionary<Type, int> ExceptionTypeMap { get; } = new Dictionary<Type, int>();
}
