using Blog.Validation;
using System.ComponentModel.DataAnnotations;

namespace Blog.Model.Identity.Dto.Requests;

public class RegisterUserRequest : IRegisterUserRequest
{
    [Required] 
    [StringLength(50, MinimumLength = 3)]
    public required string Username { get; set; }
    [Required, StringLength(100)]
    [EmailAddress]
    [UniqueEmail]
    public required string Email { get; set; }
    [Required, StringLength(100, MinimumLength = 8)]
    public required string Password { get; set; }
}
