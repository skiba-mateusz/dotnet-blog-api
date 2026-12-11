using System.ComponentModel.DataAnnotations;

namespace Blog.Model.Forum.Dto.Requests;

public class UpdatePostRequest
{
    [Required(ErrorMessage = "Post content is required")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Post must be between 10 and 1000 characters.")]
    public required string Content { get; init; }
}
