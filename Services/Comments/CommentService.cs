using Blog.DataAccess.Dao;
using Blog.Exceptions;
using Blog.Model.Forum;
using Blog.Model.Forum.Dto;

namespace Blog.Services.Comments;

public class CommentService : ICommentService
{
    private readonly ICommentDao _commentDao;
    private readonly IPostDao _postDao;

    public CommentService(ICommentDao commentDao, IPostDao postDao)
    {
        _commentDao = commentDao;
        _postDao = postDao;
    }
    public IQueryable<Comment> List(Guid postId)
    {
        var comments = _commentDao.List()
            .Where(c => c.PostId == postId)
            .OrderBy(c => c.CreatedAt);

        return comments;
    }
    public Comment Get(Guid id)
    {
        var comment = _commentDao.List().FirstOrDefault(c => c.Id == id);
        if (comment == null)
        {
            throw new NotFoundException("Comment not found");
        }

        return comment;
    }

    public async Task<Comment> Create(Guid postId, CreateCommentRequest request)
    {
        if (!_postDao.Exists(postId))
        {
            throw new NotFoundException("Post not found");
        }

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            DeletedAt = null,
            CreatedAt = DateTime.UtcNow,
            UserId = Guid.Parse("F733D7C9-CED0-4B1F-804D-22D3A64B2984"), // TODO: change
            PostId = postId
        };

        await _commentDao.Create(comment);

        return comment;
    }

    public async Task<Comment> Update(Guid id, UpdateCommentRequest request)
    {
        var existing = Get(id);
        existing.Content = request.Content;

        await _commentDao.Update(existing);

        return existing;
    }

    public async Task Delete(Guid id)
    {
        var existing = Get(id);
        existing.DeletedAt = DateTime.UtcNow;

        await _commentDao.Update(existing);
    }
}
