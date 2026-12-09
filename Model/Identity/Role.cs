namespace Blog.Model.Identity;

public class Role
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public List<UserRole>? UserRoles { get; set; }
}
