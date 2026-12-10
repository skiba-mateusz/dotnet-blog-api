using Blog.Model.Identity.Dto.Requests;
using Blog.Model.Identity.Dto.Responses;

namespace Blog.Services.Identity;

public interface IJwtService
{
    Task<LoginResponse?> Authenticate(LoginRequest request);
}
