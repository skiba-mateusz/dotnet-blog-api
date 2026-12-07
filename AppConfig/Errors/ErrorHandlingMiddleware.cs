using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Options;
using Blog.AppConfig;
using Blog.Exceptions;
using System.Runtime.ExceptionServices;
using Shop02.AppConfig;

namespace Blog.AppConfig.Errors;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ErrorHandlerOptions _options;

    public ErrorHandlingMiddleware(
        RequestDelegate next,
        IOptions<ErrorHandlerOptions> options
        )
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _options = options.Value;
    }

    /// <summary>
    /// Asynchronously invokes the <see cref="RequestDelegate"/> that processes the given <see cref="HttpContext"/> and displays an error view if an unhandled exception occurs
    /// </summary>
    /// <param name="context">Context of request to be wrapped with exception handling</param>
    /// <returns></returns>
    public async Task Invoke(HttpContext context)
    {
        ExceptionDispatchInfo? edi = null;
        try
        {
            await _next(context);

            // Do nothing if a response body has already been provided.
            if (context.Response.HasStarted
                || context.Response.StatusCode < 400
                || context.Response.StatusCode >= 600
                || context.Response.ContentLength.HasValue
                || !string.IsNullOrEmpty(context.Response.ContentType))
            {
                return;
            }
        }
        catch (Exception exception)
        {
            // Get the Exception, but don't continue processing in the catch block as its bad for stack usage.
            edi = ExceptionDispatchInfo.Capture(exception);
        }

        if (edi != null)
        {
            // process exception
            await HandleException(context, edi);
        }
        else
        {
            // didn't throw but a problematic status code
            await HandleErrorStatusCode(context);
        }
    }

    internal async Task HandleErrorStatusCode(HttpContext context)
    {
        try
        {
            var model = CreateErrorModel(context);
            await HandleErrorStatusCode(context, model);
        }
        catch (Exception)
        {
            //maybe some logging
        }
    }

    private static ErrorContext CreateErrorModel(HttpContext context, Exception? error = null)
    {
        var model = ErrorContext.CreateNewModel(context, error);
        return model;
    }


    internal async Task HandleErrorStatusCode(HttpContext context, ErrorContext errorContext)
    {
        if (ShouldRenderJson(context.Request))
        {
            await RenderErrorInJson(context, errorContext);
        }
        else
        {
            await RenderErrorInHtml(context, errorContext);
        }
    }

    internal async Task HandleException(HttpContext context, ExceptionDispatchInfo edi)
    {
        // transform status code for exception
        context.Response.StatusCode = GetStatusCodeForException(_options, edi.SourceException);

        var model = CreateErrorModel(context, edi.SourceException);

        // We can't do anything if the response has already started, just abort.
        if (context.Response.HasStarted)
        {
            edi.Throw();
        }


        try
        {
            context.Response.Clear();
            context.Response.StatusCode = model.StatusCode;
            //clear cache headers
            await HandleErrorStatusCode(context, model);
        }
        catch (Exception)
        {
            try
            {
                // We don't know what went wrong. Fall back to a generic response.
                context.Response.Clear();
                // maintain the original status code
                context.Response.StatusCode = model.StatusCode;
                //write generic response
            }
            catch
            {
                // intentionally blank
            }
        }
    }

    internal bool ShouldRenderJson(HttpRequest request)
    {
        return request.IsAjaxRequest() ||
            request.AcceptsJson() ||
            _options.IsMappedJsonPath(request.Path);
    }

    internal async Task RenderErrorInJson(HttpContext context, ErrorContext errorContext)
    {
        context.Response.ContentType = HttpRequestExtensions.JsonMediaType.MediaType.ToString();

        var apiError = new ApiError
        {
            ActivityId = errorContext.ActivityId,
            StatusCode = errorContext.StatusCode,
            StatusDescription = errorContext.StatusCodeDisplay,
            Message = errorContext.UserErrorMessage,
            Timestamp = errorContext.TimeUtc
        };
        await context.Response.WriteAsync(
            System.Text.Json.JsonSerializer.Serialize(apiError));
    }

    internal async Task RenderErrorInHtml(HttpContext context, ErrorContext errorContext)
    {
        context.Response.ContentType = HttpRequestExtensions.TextHtmlMediaType.ToString();
        var htmlString = $"<html><head><title>Error:{errorContext.UserErrorMessage}</title></head><body>{errorContext.StatusCodeDisplay}<br/>{errorContext.UserErrorMessage}</body></html>";
        await context.Response.WriteAsync(htmlString);
    }

    internal static int GetStatusCodeForException(ErrorHandlerOptions options, Exception exception)
    {
        if (options.ExceptionTypeMap.TryGetValue(exception.GetType(), out var status))
        {
            return status;
        }

        // default to unhandled
        return StatusCodes.Status500InternalServerError;
    }

}
