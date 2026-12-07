using Blog.DataAccess.Dao;
using Blog.Exceptions;
using Blog.Model.Forum;
using Blog.Model.Forum.Dto;
using Blog.Services.Posts;
using Thread = Blog.Model.Forum.Thread;

namespace Blog.Services.Threads;

public class PostService : IPostService
{
    private readonly IPostDao _dao;

    public PostService(IPostDao dao)
    {
        _dao = dao;
    }
    public IQueryable<Post> List(Guid threadId)
    {
        return _dao.List()
                .Where(p => p.ThreadId == threadId && p.DeletedAt == null)
                .OrderBy(p => p.CreatedAt);
    }

    public Post Get(Guid id)
    {
        var post = _dao.List().FirstOrDefault(p => p.Id == id);
        if (post == null)
        {
            throw new NotFoundException("Post not found");
        }

        return post;
    }


    public async Task<Post> Create(Guid threadId, CreatePostRequest request)
    {
        var post = new Post
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            UserId = Guid.Parse("F733D7C9-CED0-4B1F-804D-22D3A64B2984"),
            DeletedAt = null,
            CreatedAt = DateTime.UtcNow,
            ThreadId = threadId
        };

        await _dao.Create(post);

        return post;
    }

    public async Task<Post> Update(Guid id, UpdatePostRequest request)
    {
        var existing = Get(id);
        existing.Content = request.Content;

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
