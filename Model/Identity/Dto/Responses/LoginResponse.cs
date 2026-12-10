namespace Blog.Model.Identity.Dto.Responses;

public class LoginResponse
{
    public string? Username { get; set; }
    public string? AccessToken { get; set; }
    public int ExpiresInSeconds { get; set; }
}

