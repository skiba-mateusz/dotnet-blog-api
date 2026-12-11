using Blog.Model.Identity;
using Blog.Model.Identity.Dto.Requests;
using Blog.Model.Identity.Dto.Responses;

namespace Blog.Services.Identity;

public interface IUserService
{
    public Task<UserResponse> Register(IRegisterUserRequest request);
    public IQueryable<UserResponse> List();
    public UserResponse Get(Guid id);
    public UserProfileResponse GetProfile(Guid id);
    public Task<UserResponse> Update(Guid id, Guid userId, bool isAdmin, UpdateUserRequest request);
    public Task Delete(Guid id, Guid userId, bool isAdmin);
    public Task Block(Guid id, Guid adminId, BlockUserRequest request);
    public Task Unblock(Guid id);

}
