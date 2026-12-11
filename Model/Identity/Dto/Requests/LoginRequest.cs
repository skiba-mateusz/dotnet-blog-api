using Blog.Validation;
using System.ComponentModel.DataAnnotations;

namespace Blog.Model.Identity.Dto.Requests;

public class LoginRequest
{
    [Required, StringLength(100)]
    [EmailAddress]
    public required string Email { get; set; }
    [Required, StringLength(100, MinimumLength = 6)]
    public required string Password { get; set; }
}
