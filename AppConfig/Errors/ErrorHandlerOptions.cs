namespace Blog.AppConfig.Errors;

public class ErrorHandlerOptions
{
    private static readonly PathString Root = new("/");

    /// <summary>
    /// Map known exceptions to http status codes
    /// </summary>
    public IDictionary<Type, int> ExceptionTypeMap { get; } = new Dictionary<Type, int>();

    /// <summary>
    /// List of paths to force JSON responses when an error occurs
    /// </summary>
    public List<PathString> JsonPaths { get; } = new List<PathString>();

    public bool IsMappedJsonPath(PathString path)
    {
        return JsonPaths.Any(i => i.Equals(Root) || path.StartsWithSegments(i));
    }
}
