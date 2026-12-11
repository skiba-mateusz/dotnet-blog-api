using Blog.DataAccess.Dao;
using Blog.Exceptions;
using Blog.Model.Identity;
using Blog.Model.Identity.Dto.Requests;
using Blog.Model.Identity.Dto.Responses;

namespace Blog.Services.Identity;

public class UserService : IUserService
{
    private readonly IUserDao _dao;

    public UserService(IUserDao dao)
    {
        _dao = dao;
    }

    public IQueryable<UserResponse> List()
    {
        return _dao.List()
            .OrderBy(u => u.CreatedAt)
            .Select(u => new UserResponse
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    CreatedAt = u.CreatedAt,
                }
            );
    }

    public UserResponse Get(Guid id)
    {
        var user = List().FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }

        return user;
    }

    public UserProfileResponse GetProfile(Guid id)
    {
        var user = Get(id);

        return new UserProfileResponse
        {
            Id = user.Id,
            Username = user.Username,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<UserResponse> Update(Guid id, Guid userId, bool isAdmin, UpdateUserRequest request)
    {
        if (id != userId && !isAdmin)
        {
            throw new ForbiddenException("You can update only your own account");
        }

        var existing = await _dao.GetById(id);
        if (existing == null)
        {
            throw new NotFoundException("User not found");
        }

        existing.Username = request.Username;
        existing.Email = request.Email;

        await _dao.Update(existing);

        var response = new UserResponse
        {
            Id = existing.Id,
            Username = existing.Username,
            Email = existing.Email,
            CreatedAt = existing.CreatedAt,
        };

        return response;
    }

    public async Task Delete(Guid id, Guid userId, bool isAdmin)
    {
        if (id != userId && !isAdmin)
        {
            throw new ForbiddenException("You can delete only your own account");
        }

        if (id == userId && isAdmin)
        {
            throw new ForbiddenException("Admin cannot delete its own account");
        }

        var existing = await _dao.GetById(id);
        if (existing == null)
        {
            throw new NotFoundException("User not found");
        }

        existing.Username = $"deleted_{existing.Id:N}";
        existing.Email = $"{existing.Id:N}@deleted.local";
        existing.DeletedAt = DateTime.UtcNow;
        existing.PasswordHash = string.Empty;

        await _dao.Update(existing);
    }
}
