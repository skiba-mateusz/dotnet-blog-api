using Blog.Model.Identity;
using Blog.Model.Identity.Dto;
using Microsoft.EntityFrameworkCore;

namespace Blog.DataAccess.Dao;

public class UserDao : IUserDao
{
    private readonly BlogDbContext _context;

    public UserDao(BlogDbContext context)
    {
        _context = context;
    }

    public IQueryable<User> List()
    {
        return GetDbSet();
    }

    public Task<User?> GetById(Guid id)
    {
        var user = GetDbSet()
            .Include(u => u.UserRoles)!
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id);

        return user;
    }

    public Task<User?> GetByEmail(string email)
    {
        var user = GetDbSet()
            .Include(u => u.UserRoles)!
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == email && u.DeletedAt == null);

        return user;
    }

    public async Task Create(User user)
    {
        GetDbSet().Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task Update(User user)
    {
        GetDbSet().Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task<Role?> GetRoleByName(string name)
    {
        return await _context.Roles.FirstOrDefaultAsync(r => r.Name == name);
    }

    private DbSet<User> GetDbSet()
    {
        return _context.Users;
    }
}
