namespace Blog.Model.Identity.Dto.Responses;

public class UserResponse : UserProfileResponse
{
    public required string Email { get; set; }
}
