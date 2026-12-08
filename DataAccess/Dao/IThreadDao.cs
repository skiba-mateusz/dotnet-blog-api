using Thread = Blog.Model.Forum.Thread;

namespace Blog.DataAccess.Dao;

public interface IThreadDao
{
    public IQueryable<Thread> List();
    public Task Create(Thread thread);
    public Task Update(Thread thread);
    public bool Exists(Guid id);
}
