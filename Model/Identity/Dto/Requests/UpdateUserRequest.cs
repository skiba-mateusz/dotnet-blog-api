using System.ComponentModel.DataAnnotations;

namespace Blog.Model.Identity.Dto.Requests;

public class UpdateUserRequest
{
    [StringLength(50, MinimumLength = 3)]
    public required string Username { get; set; }

    [EmailAddress, StringLength(100)]
    public required string Email { get; set; }
}
