using Blog.Model.Forum;
using Thread = Blog.Model.Forum.Thread;

namespace Blog.DataAccess.Dao;

public interface IPostDao
{
    public IQueryable<Post> List();
    public Task Create(Post post);
    public Task Update(Post post);
    public bool Exists(Guid id);
    public Task<Post?> GetByIdWithDeleted(Guid id);
}
