using Blog.Model.Identity.Dto.Requests;
using Blog.Validation;
using System.ComponentModel.DataAnnotations;

namespace Blog.Model.V2.Identity.Dto.Requests;

public class RegisterUserRequestV2 : IRegisterUserRequest
{
    [Required] 
    [StringLength(50, MinimumLength = 3)]
    [UniqueUsername]
    public required string Username { get; set; }
    [Required, StringLength(100)]
    [EmailAddress]
    [UniqueEmail]
    public required string Email { get; set; }
    [Required, StringLength(100, MinimumLength = 8)]
    public required string Password { get; set; }
}
