using System.Text.RegularExpressions;
using BlogPlatform.Api.Domain;
using BlogPlatform.Api.Features.Auth;
using BlogPlatform.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Api.Features.Posts;

public sealed class PostService(BlogDbContext db)
{
    public async Task<Post> CreateDraftAsync(CurrentUser actor, CreateDraftRequest request, CancellationToken cancellationToken)
    {
        if (!actor.HasAnyRole(BlogRole.Author, BlogRole.Admin))
        {
            throw new UnauthorizedAccessException("Only authors and admins can create drafts.");
        }

        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Body))
        {
            throw new ArgumentException("Title and body are required.");
        }

        var post = new Post
        {
            Title = request.Title,
            Excerpt = request.Excerpt,
            Body = request.Body,
            Slug = $"{Slugify(request.Title)}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds():x}",
            AuthorId = actor.Id,
            WorkflowItems =
            [
                new WorkflowHistory
                {
                    To = PostStatus.Draft,
                    ActorId = actor.Id,
                    ActorName = actor.Email,
                    Note = "Draft created"
                }
            ]
        };

        db.Posts.Add(post);
        await db.SaveChangesAsync(cancellationToken);
        return post;
    }

    public async Task<Post> TransitionAsync(CurrentUser actor, Guid postId, TransitionPostRequest request, CancellationToken cancellationToken)
    {
        var post = await db.Posts.Include(item => item.WorkflowItems).SingleOrDefaultAsync(item => item.Id == postId, cancellationToken)
            ?? throw new KeyNotFoundException("Post was not found.");

        if (request.Action == WorkflowAction.Submit && post.AuthorId != actor.Id && !actor.Roles.Contains(BlogRole.Admin))
        {
            throw new UnauthorizedAccessException("Authors can only submit their own drafts.");
        }

        var previous = post.Status;
        var next = PostWorkflow.Next(previous, request.Action, actor.Roles);

        post.Status = next;
        post.ReviewNotes = request.Note ?? post.ReviewNotes;
        post.UpdatedAt = DateTimeOffset.UtcNow;
        post.PublishedAt = next == PostStatus.Published ? DateTimeOffset.UtcNow : post.PublishedAt;
        post.WorkflowItems.Add(new WorkflowHistory
        {
            From = previous,
            To = next,
            ActorId = actor.Id,
            ActorName = actor.Email,
            Note = request.Note
        });

        await db.SaveChangesAsync(cancellationToken);
        return post;
    }

    public async Task<IReadOnlyList<PublicPostResponse>> ListPublicPostsAsync(CancellationToken cancellationToken)
    {
        return await db.Posts
            .Where(post => post.Status == PostStatus.Published)
            .OrderByDescending(post => post.PublishedAt)
            .Select(post => new PublicPostResponse(
                post.Id,
                post.Slug,
                post.Title,
                post.Excerpt,
                post.PublishedAt,
                new AuthorSummary(post.AuthorId, post.Author!.DisplayName, post.Author.Bio)))
            .ToListAsync(cancellationToken);
    }

    public async Task<object> GetAuthorPageAsync(Guid authorId, CancellationToken cancellationToken)
    {
        var author = await db.Users
            .Where(user => user.Id == authorId)
            .Select(user => new
            {
                user.Id,
                user.DisplayName,
                user.Bio,
                Posts = user.Posts
                    .Where(post => post.Status == PostStatus.Published)
                    .OrderByDescending(post => post.PublishedAt)
                    .Select(post => new { post.Id, post.Slug, post.Title, post.Excerpt, post.PublishedAt })
                    .ToList()
            })
            .SingleOrDefaultAsync(cancellationToken);

        return author ?? throw new KeyNotFoundException("Author was not found.");
    }

    public async Task<IReadOnlyList<EditorialQueueItem>> ListEditorialQueueAsync(CurrentUser actor, CancellationToken cancellationToken)
    {
        if (!actor.HasAnyRole(BlogRole.Editor, BlogRole.Admin))
        {
            throw new UnauthorizedAccessException("Only editors and admins can view the queue.");
        }

        return await db.Posts
            .Where(post => post.Status == PostStatus.InReview || post.Status == PostStatus.ChangesRequested || post.Status == PostStatus.Approved)
            .OrderBy(post => post.Status)
            .ThenBy(post => post.UpdatedAt)
            .Select(post => new EditorialQueueItem(post.Id, post.Title, post.Status, post.Author!.DisplayName, post.UpdatedAt))
            .ToListAsync(cancellationToken);
    }

    private static string Slugify(string title)
    {
        return Regex.Replace(title.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
    }
}
