using System.ComponentModel.DataAnnotations;

namespace Blog.Model.Forum.Dto.Requests;

public class CreateCommentRequest
{
    [Required(ErrorMessage = "Comment content is required")]
    [StringLength(300, MinimumLength = 1, ErrorMessage = "Comment must be between 1 and 300 characters.")]
    public required string Content { get; set; }
}
