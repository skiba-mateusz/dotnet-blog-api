using Blog.Model.Forum;
using Blog.Model.Forum.Dto.Requests;
using Thread = Blog.Model.Forum.Thread;

namespace Blog.Services.Threads;

public interface IThreadService
{
    public IQueryable<Thread> List();
    public Thread Get(Guid id);
    public Task<Thread> Create(Guid userId, CreateThreadRequest thread);
    public Task<Thread> Update(Guid id, Guid userId, UpdateThreadRequest thread);
    public Task Delete(Guid id, Guid userId, bool isAdmin);
}
