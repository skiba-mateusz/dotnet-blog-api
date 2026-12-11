using Blog.Model.Forum;
using Microsoft.EntityFrameworkCore;
using Thread = Blog.Model.Forum.Thread;

namespace Blog.DataAccess.Dao;

public class PostDao : IPostDao
{
    private readonly BlogDbContext _context;

    public PostDao(BlogDbContext context)
    {
        _context = context;
    }

    public IQueryable<Post> List()
    {
        return GetDbSet();
    }

    public async Task Create(Post post)
    {
        GetDbSet().Add(post);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Post post)
    {
        GetDbSet().Update(post);
        await _context.SaveChangesAsync();
    }

    public bool Exists(Guid id)
    {
        return GetDbSet().Any(p => p.Id == id);
    }

    public async Task<Post?> GetByIdWithDeleted(Guid id)
    {
        return await GetDbSet().IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == id);
    }

    private DbSet<Post> GetDbSet()
    {
        return _context.Posts;
    }
}
