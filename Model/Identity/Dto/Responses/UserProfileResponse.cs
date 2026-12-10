namespace Blog.Model.Identity.Dto.Responses;

public class UserProfileResponse
{
    public Guid Id { get; set; }
    public required string Username { get; set; }
    public DateTime CreatedAt { get; set; }
}
