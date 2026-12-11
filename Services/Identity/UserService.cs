using Blog.AppConfig.Identity;
using Blog.DataAccess.Dao;
using Blog.Exceptions;
using Blog.Model.Identity;
using Blog.Model.Identity.Dto.Requests;
using Blog.Model.Identity.Dto.Responses;

namespace Blog.Services.Identity;

public class UserService : IUserService
{
    private readonly IUserDao _dao;
    private readonly IHashService _hashService;

    public UserService(IUserDao dao, IHashService hashService)
    {
        _dao = dao;
        _hashService = hashService;
    }

    public async Task<UserResponse> Register(IRegisterUserRequest request)
    {
        var role = await _dao.GetRoleByName(Roles.User);
        if (role == null)
        {
            throw new BadRequestException("Default user role does not exist");
        }

        var id = Guid.NewGuid();
        var user = new User
        {
            Id = id,
            Username = request.Username,
            Email = request.Email,
            PasswordHash = _hashService.Hash(request.Password),
            CreatedAt = DateTime.UtcNow,
            UserRoles = new List<UserRole> { new() { RoleId = role.Id, UserId = id } }
        };

        await _dao.Create(user);

        return new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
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

    public async Task Block(Guid id, Guid userId, BlockUserRequest request)
    {
        if (id == userId)
        {
            throw new ForbiddenException("You can't block your own account");
        }

        var user = await GetActive(id);
        user.BlockedUntil = DateTime.UtcNow.AddHours(request.Hours);

        await _dao.Update(user);
    }
    public async Task Unblock(Guid id)
    {
        var user = await GetActive(id);
        user.BlockedUntil = null;
        await _dao.Update(user);
    }

    private async Task<User> GetActive(Guid id)
    {
        var user = await _dao.GetById(id);
        if (user == null || user.DeletedAt != null)
        {
            throw new NotFoundException("User not found");
        }

        return user;
    }
}
