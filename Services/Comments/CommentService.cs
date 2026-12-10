using Blog.DataAccess.Dao;
using Blog.Exceptions;
using Blog.Model.Forum;
using Blog.Model.Forum.Dto;
using Blog.Model.Identity;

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

    public async Task<Comment> Update(Guid id, Guid userId, UpdateCommentRequest request)
    {
        var existing = Get(id);
        if (existing.UserId != userId)
        {
            throw new ForbiddenException("You can update only your own comments");
        }

        existing.Content = request.Content;

        await _commentDao.Update(existing);

        return existing;
    }

    public async Task Delete(Guid id, Guid userId, bool isAdmin)
    {
        var existing = Get(id);
        if (existing.UserId != userId && !isAdmin)
        {
            throw new ForbiddenException("You can only delete your own comments");
        }

        existing.DeletedAt = DateTime.UtcNow;

        await _commentDao.Update(existing);
    }
}
