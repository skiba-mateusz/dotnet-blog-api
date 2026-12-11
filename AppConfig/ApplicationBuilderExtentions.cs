using System.ComponentModel.DataAnnotations;
using Blog.AppConfig.Errors;
using Blog.Exceptions;
using Options = Microsoft.Extensions.Options.Options;

namespace Blog.AppConfig;

public static class ApplicationBuilderExtentions
{
    public static IApplicationBuilder AddExceptionHandler(this IApplicationBuilder app)
    {
        var errorHandlingOptions = new ErrorHandlerOptions();

        errorHandlingOptions.ExceptionTypeMap.Add(typeof(NotFoundException), StatusCodes.Status404NotFound);
        errorHandlingOptions.ExceptionTypeMap.Add(typeof(BadRequestException), StatusCodes.Status400BadRequest);
        errorHandlingOptions.ExceptionTypeMap.Add(typeof(ValidationException), StatusCodes.Status400BadRequest);
        errorHandlingOptions.ExceptionTypeMap.Add(typeof(ForbiddenException), StatusCodes.Status403Forbidden);

        var createdOption = Options.Create(errorHandlingOptions);
        app.UseMiddleware<ErrorHandlingMiddleware>(createdOption);
        return app;
    }
}
