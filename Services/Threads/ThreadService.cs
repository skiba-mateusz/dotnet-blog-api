using Blog.DataAccess.Dao;
using Blog.Exceptions;
using Blog.Model.Forum;
using Blog.Model.Forum.Dto.Requests;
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


    public async Task<Thread> Create(Guid userId, CreateThreadRequest request)
    {
        var thread = new Thread
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            UserId = userId,
            DeletedAt = null,
            CreatedAt = DateTime.UtcNow
        };

        await _dao.Create(thread);

        return thread;
    }

    public async Task<Thread> Update(Guid id, Guid userId, UpdateThreadRequest request)
    {
        var existing = Get(id);
        if(existing.UserId != userId)
        {
            throw new ForbiddenException("You can update only your own threads");
        }

        existing.Title = request.Title;

        await _dao.Update(existing);

        return existing;
    }

    public async Task Delete(Guid id, Guid userId, bool isAdmin)
    {
        var existing = Get(id);
        if(existing.UserId != userId && !isAdmin)
        {
            throw new ForbiddenException("You can only delete your own threads");
        }

        existing.DeletedAt = DateTime.UtcNow;

        await _dao.Update(existing);
    }
}
