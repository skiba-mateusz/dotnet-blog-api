using Blog.Model.Identity;
using Blog.Services.Identity;
using System.ComponentModel.DataAnnotations;

namespace Blog.Validation;

public class DuplicateEmailAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if(value == null)
        {
            return ValidationResult.Success;
        }

        var email = value as string;
        if(email == null)
        {
            return ValidationResult.Success;
        }

        var httpContextAccessor = validationContext.GetService<IHttpContextAccessor>();
        if (httpContextAccessor == null)
        {
            return ValidationResult.Success;
        }
        var request = httpContextAccessor.HttpContext?.Request;
        if (request == null)
        {
            return ValidationResult.Success;
        }

        var id = request.RouteValues["id"];

        Guid guid;
        if(!Guid.TryParse(id?.ToString(), out guid))
        {
            return ValidationResult.Success;
        }

        var service = validationContext.GetRequiredService<IUserService>();

        var exists = service.List().Any(c => c.Email == email && c.Id != guid);

        if(!exists)
        {
            return ValidationResult.Success;
        }

        throw new ValidationException($"Resource with given {nameof(User.Email)} already exists");
    }
}
