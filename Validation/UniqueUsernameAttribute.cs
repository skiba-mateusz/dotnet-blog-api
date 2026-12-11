using Blog.Model;
using Blog.Model.Identity;
using Blog.Services.Identity;
using System.ComponentModel.DataAnnotations;

namespace Blog.Validation;

public class UniqueUsernameAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if(value == null)
        {
            return ValidationResult.Success;
        }

        var username = value as string;
        if(username == null)
        {
            return ValidationResult.Success;
        }

        var service = validationContext.GetRequiredService<IUserService>();

        var exists = service.List().Any(c => c.Username == username);

        if(!exists)
        {
            return ValidationResult.Success;
        }

        throw new ValidationException($"Resource with given {nameof(User.Username)} already exists");
    }
}
