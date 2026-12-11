using Blog.DataAccess.Dao;
using Blog.Model.Forum;
using Blog.Model.Forum.Dto.Requests;

namespace Blog.Services.Comments;

public interface ICommentService
{
    public IQueryable<Comment> List(Guid postId);
    public Comment Get(Guid id);
    public Task<Comment> Create(Guid postId, Guid userId, CreateCommentRequest request);
    public Task<Comment> Update(Guid id, Guid userId, UpdateCommentRequest request);
    public Task Delete(Guid id, Guid userId, bool isAdmin);
}
