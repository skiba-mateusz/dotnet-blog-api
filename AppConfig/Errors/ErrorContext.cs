using Microsoft.AspNetCore.WebUtilities;

namespace Blog.AppConfig.Errors;

public class ErrorContext
{
    /// <summary>
    /// The <see cref="HttpResponse"/> status code
    /// </summary>
    public int StatusCode { get; set; }
    /// <summary>
    /// The <see cref="StatusCode"/> and the corresponding reason phrase
    /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public string StatusCodeDisplay { get; set; }

    /// <summary>
    /// End-user-safe error message
    /// </summary>
    public string UserErrorMessage { get; set; }

    /// <summary>
    /// The GUID to be logged by an error handler
    /// </summary>
    public string ActivityId { get; set; }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

    /// <summary>
    /// Time of exception
    /// </summary>
    public DateTime TimeUtc { get; set; }

    public static ErrorContext CreateNewModel(HttpContext context, Exception? exception)
    {
        var model = new ErrorContext();
        model.StatusCode = context.Response.StatusCode;
        model.ActivityId = Guid.NewGuid().ToString("D").ToUpper();
        model.TimeUtc = DateTime.UtcNow;
        model.UserErrorMessage = model.StatusCode < 500 ? (exception?.Message) ?? "Oops error" : "internal error";
        model.StatusCodeDisplay = $"{model.StatusCode} - {ReasonPhrases.GetReasonPhrase(model.StatusCode)}";
        return model;
    }
}
