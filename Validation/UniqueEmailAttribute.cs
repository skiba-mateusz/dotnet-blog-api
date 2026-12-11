using Blog.Model;
using Blog.Model.Identity;
using Blog.Services.Identity;
using System.ComponentModel.DataAnnotations;

namespace Blog.Validation;

public class UniqueEmailAttribute : ValidationAttribute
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

        var service = validationContext.GetRequiredService<IUserService>();

        var exists = service.List().Any(c => c.Email == email);

        if(!exists)
        {
            return ValidationResult.Success;
        }

        throw new ValidationException($"Resource with given {nameof(User.Email)} already exists");
    }
}
