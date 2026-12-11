using System.ComponentModel.DataAnnotations;

namespace Blog.Model.Forum.Dto.Requests;

public class UpdateThreadRequest
{
    [Required(ErrorMessage = "Thread title is required")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters.")]
    public required string Title { get; init; }
}
