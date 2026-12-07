using System.ComponentModel.DataAnnotations;

namespace Blog.Model.Forum.Dto;

public class CreatePostRequest
{
    [Required(ErrorMessage = "Post content is required")]
    [StringLength(5000, MinimumLength = 100, ErrorMessage = "Post must be between 100 and 5000 characters.")]
    public required string Content { get; init; }
}
