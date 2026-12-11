using Blog.Model.Identity;

namespace Blog.DataAccess.Dao;

public interface IUserDao
{
    public IQueryable<User> List();
    public Task<User?> GetById(Guid id);
    public Task<User?> GetByEmail(string email);
    public Task Create(User user);
    public Task Update(User user);
    public Task<Role?> GetRoleByName(string name);
}
