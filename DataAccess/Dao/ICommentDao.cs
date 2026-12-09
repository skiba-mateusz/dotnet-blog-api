using Blog.Model.Forum;

namespace Blog.DataAccess.Dao;

public interface ICommentDao
{
    public IQueryable<Comment> List();
    public Task Create(Comment post);
    public Task Update(Comment post);
}
