using BlogPlatform.Api.Domain;
using BlogPlatform.Api.Features.Auth;
using BlogPlatform.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Api.Features.Comments;

public sealed class CommentService(BlogDbContext db)
{
    public async Task<Comment> SubmitAsync(CurrentUser? actor, SubmitCommentRequest request, CancellationToken cancellationToken)
    {
        if (request.Body.Trim().Length < 2)
        {
            throw new ArgumentException("Comment body is too short.");
        }

        var postExists = await db.Posts.AnyAsync(post => post.Id == request.PostId && post.Status == PostStatus.Published, cancellationToken);
        if (!postExists)
        {
            throw new KeyNotFoundException("Published post was not found.");
        }

        var comment = new Comment
        {
            PostId = request.PostId,
            Body = request.Body,
            AuthorId = actor?.Id,
            GuestName = actor is null ? request.GuestName ?? "Guest" : null,
            Status = CommentStatus.Pending
        };

        db.Comments.Add(comment);
        await db.SaveChangesAsync(cancellationToken);
        return comment;
    }

    public async Task<IReadOnlyList<object>> ListModerationQueueAsync(CurrentUser actor, CancellationToken cancellationToken)
    {
        if (!actor.HasAnyRole(BlogRole.Editor, BlogRole.Admin))
        {
            throw new UnauthorizedAccessException("Only editors and admins can moderate comments.");
        }

        return await db.Comments
            .Where(comment => comment.Status == CommentStatus.Pending)
            .OrderBy(comment => comment.CreatedAt)
            .Select(comment => new
            {
                comment.Id,
                comment.Body,
                comment.GuestName,
                Post = new { comment.Post!.Id, comment.Post.Title, comment.Post.Slug },
                Author = comment.Author == null ? null : new { comment.Author.Id, comment.Author.DisplayName }
            })
            .Cast<object>()
            .ToListAsync(cancellationToken);
    }

    public async Task<Comment> ModerateAsync(CurrentUser actor, Guid commentId, ModerateCommentRequest request, CancellationToken cancellationToken)
    {
        if (!actor.HasAnyRole(BlogRole.Editor, BlogRole.Admin))
        {
            throw new UnauthorizedAccessException("Only editors and admins can moderate comments.");
        }

        var comment = await db.Comments.SingleOrDefaultAsync(item => item.Id == commentId, cancellationToken)
            ?? throw new KeyNotFoundException("Comment was not found.");

        comment.Status = request.Decision.Equals("APPROVED", StringComparison.OrdinalIgnoreCase)
            ? CommentStatus.Approved
            : CommentStatus.Rejected;
        comment.ModeratedById = actor.Id;
        comment.ModerationNote = request.Note;
        comment.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return comment;
    }
}
