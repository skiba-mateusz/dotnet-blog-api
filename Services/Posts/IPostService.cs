using Blog.Model.Forum;
using Blog.Model.Forum.Dto.Requests;
using Thread = Blog.Model.Forum.Thread;

namespace Blog.Services.Posts;

public interface IPostService
{
    public IQueryable<Post> List(Guid threadId);
    public Post Get(Guid id);
    public Task<Post> Create(Guid threadId, Guid userId, CreatePostRequest request);
    public Task<Post> Update(Guid id, Guid userId, UpdatePostRequest request);
    public Task Delete(Guid id, Guid userId, bool isAdmin);
    public Task Restore(Guid id);
}
