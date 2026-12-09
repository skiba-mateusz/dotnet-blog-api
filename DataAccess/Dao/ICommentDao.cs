using Blog.Model.Forum;

namespace Blog.DataAccess.Dao;

public interface ICommentDao
{
    public IQueryable<Comment> List();
    public Task Create(Comment comment);
    public Task Update(Comment comment);
}
