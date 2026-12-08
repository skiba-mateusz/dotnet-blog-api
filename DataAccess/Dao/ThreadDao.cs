using Microsoft.EntityFrameworkCore;
using Thread = Blog.Model.Forum.Thread;

namespace Blog.DataAccess.Dao;

public class ThreadDao : IThreadDao
{
    private readonly BlogDbContext _context;

    public ThreadDao(BlogDbContext context)
    {
        _context = context;
    }

    public IQueryable<Thread> List()
    {
        return GetDbSet();
    }

    public async Task Create(Thread thread)
    {
        GetDbSet().Add(thread);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Thread thread)
    {
        GetDbSet().Update(thread);
        await _context.SaveChangesAsync();
    }

    public bool Exists(Guid id)
    {
        return GetDbSet().Any(t => t.Id == id);
    }

    private DbSet<Thread> GetDbSet()
    {
        return _context.Threads;
    }
}
