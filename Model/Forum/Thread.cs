using Blog.Model.Identity;

namespace Blog.Model.Forum;

public class Thread
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public List<Post>? Posts { get; set; }
}
