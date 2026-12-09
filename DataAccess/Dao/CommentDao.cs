using Blog.Model.Forum;
using Microsoft.EntityFrameworkCore;

namespace Blog.DataAccess.Dao;

public class CommentDao : ICommentDao
{
    private readonly BlogDbContext _context;

    public CommentDao(BlogDbContext context)
    {
        _context = context;
    }

    public IQueryable<Comment> List()
    {
        return GetDbSet();
    }

    public async Task Create(Comment comment)
    {
        GetDbSet().Add(comment);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Comment comment)
    {
        GetDbSet().Update(comment);
        await _context.SaveChangesAsync();
    }

    private DbSet<Comment> GetDbSet()
    {
        return _context.Comments;
    }
}
