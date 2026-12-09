using Blog.Model.Identity;

namespace Blog.Model.Forum;

public class Post
{
    public Guid Id { get; set; }
    public required string Content { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid ThreadId { get; set; }
    public Thread? Thread { get; set; }
    public List<Comment>? Comments { get; set; }
}
