using Blog.Model.Forum;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using Thread = Blog.Model.Forum.Thread;

namespace Blog.Model.Identity;

public class User
{
    public Guid Id { get; set; }
    public required string Username { get; set; }
    [JsonIgnore, IgnoreDataMember]
    public string Email { get; set; } = string.Empty;
    [JsonIgnore, IgnoreDataMember]
    public string PasswordHash { get; set; } = string.Empty;
    [JsonIgnore, IgnoreDataMember]
    public DateTime? BlockedUntil { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<Thread>? Threads { get; set; }
    public List<Post>? Posts { get; set; }
    public List<Comment>? Comments { get; set; }
    public List<UserRole>? UserRoles { get; set; }
}
