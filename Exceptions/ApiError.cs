namespace Blog.Exceptions;

public class ApiError
{
    /// <summary>
    /// Activity ID that uniquely tracks this error.
    /// </summary>
    public string? ActivityId { get; set; }
    /// <summary>
    /// HTTP status code applicable to the error.
    /// </summary>
    public int StatusCode { get; set; }
    /// <summary>
    /// Short description of the HTTP status code.
    /// </summary>
    public string? StatusDescription { get; set; }
    /// <summary>
    /// User-friendly error message.
    /// </summary>
    public string? Message { get; set; }
    /// <summary>
    /// Time when the error occurred in UTC time.
    /// </summary>
    public DateTime Timestamp { get; set; }
}
