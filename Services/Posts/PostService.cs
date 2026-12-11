using Blog.DataAccess.Dao;
using Blog.Exceptions;
using Blog.Model.Forum;
using Blog.Model.Forum.Dto.Requests;
using Blog.Services.Posts;
using Thread = Blog.Model.Forum.Thread;

namespace Blog.Services.Threads;

public class PostService : IPostService
{
    private readonly IPostDao _postDao;
    private readonly IThreadDao _threadDao;


    public PostService(IPostDao postDao, IThreadDao threadDao)
    {
        _postDao = postDao;
        _threadDao = threadDao;
    }

    public IQueryable<Post> List(Guid threadId)
    {
        return _postDao.List()
                .Where(p => p.ThreadId == threadId)
                .OrderBy(p => p.CreatedAt);
    }

    public Post Get(Guid id)
    {
        var post = _postDao.List().FirstOrDefault(p => p.Id == id);
        if (post == null)
        {
            throw new NotFoundException("Post not found");
        }

        return post;
    }


    public async Task<Post> Create(Guid threadId, Guid userId, CreatePostRequest request)
    {
        if (!_threadDao.Exists(threadId))
        {
            throw new NotFoundException("Thread not found");
        }

        var post = new Post
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            UserId = userId,
            DeletedAt = null,
            CreatedAt = DateTime.UtcNow,
            ThreadId = threadId
        };

        await _postDao.Create(post);

        return post;
    }

    public async Task<Post> Update(Guid id, Guid userId, UpdatePostRequest request)
    {
        var existing = Get(id);
        if (existing.UserId != userId)
        {
            throw new ForbiddenException("You can update only your own posts");
        }

        existing.Content = request.Content;

        await _postDao.Update(existing);

        return existing;
    }

    public async Task Delete(Guid id, Guid userId, bool isAdmin)
    {
        var existing = Get(id);
        if(existing.UserId != userId && !isAdmin)
        {
            throw new ForbiddenException("You can only delete your own posts");
        }

        existing.DeletedAt = DateTime.UtcNow;

        await _postDao.Update(existing);
    }

    public async Task Restore(Guid id)
    {
        var post = await _postDao.GetByIdWithDeleted(id);
        if (post == null || post.DeletedAt == null)
        {
            throw new NotFoundException("Deleted post not found");
        }

        if (!_threadDao.Exists(post.ThreadId))
        {
            throw new NotFoundException("Thread not found");
        }

        post.DeletedAt = null;

        await _postDao.Update(post);
    }
}
