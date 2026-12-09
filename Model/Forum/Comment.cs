using Blog.Model.Identity;

namespace Blog.Model.Forum;

public class Comment
{
    public Guid Id { get; set; }
    public required string Content { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid PostId { get; set; }
    public Post? Post { get; set; }
}
