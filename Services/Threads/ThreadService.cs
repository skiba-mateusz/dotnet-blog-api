using Blog.DataAccess.Dao;
using Blog.Exceptions;
using Blog.Model.Forum;
using Blog.Model.Forum.Dto;
using Thread = Blog.Model.Forum.Thread;

namespace Blog.Services.Threads;

public class ThreadService : IThreadService
{
    private readonly IThreadDao _dao;

    public ThreadService(IThreadDao dao)
    {
        _dao = dao;
    }
    public IQueryable<Thread> List()
    {
        return _dao.List();
    }

    public Thread Get(Guid id)
    {
        var thread = _dao.List().FirstOrDefault(t => t.Id == id);
        if (thread == null)
        {
            throw new NotFoundException("Thread not found");
        }

        return thread;
    }


    public async Task<Thread> Create(CreateThreadRequest request)
    {
        var thread = new Thread
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            UserId = Guid.Parse("F733D7C9-CED0-4B1F-804D-22D3A64B2984"),
            DeletedAt = null,
            CreatedAt = DateTime.UtcNow
        };

        await _dao.Create(thread);

        return thread;
    }

    public async Task<Thread> Update(Guid id, UpdateThreadRequest request)
    {
        var existing = Get(id);
        existing.Title = request.Title;

        await _dao.Update(existing);

        return existing;
    }

    public async Task Delete(Guid id)
    {
        var existing = Get(id);
        existing.DeletedAt = DateTime.UtcNow;

        await _dao.Update(existing);
    }
}
