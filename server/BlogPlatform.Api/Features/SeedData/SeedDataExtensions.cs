using BlogPlatform.Api.Domain;
using BlogPlatform.Api.Features.Auth;
using BlogPlatform.Api.Infrastructure;

namespace BlogPlatform.Api.Features.SeedData;

public static class SeedDataExtensions
{
    public static async Task SeedDemoDataAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BlogDbContext>();

        if (db.Users.Any())
        {
            return;
        }

        var maya = new User
        {
            Id = SeedIds.AuthorMayaId,
            Email = "maya.author@example.com",
            DisplayName = "Maya Chen",
            Bio = "Writes about resilient engineering teams.",
            Roles = [BlogRole.Author]
        };
        var leo = new User
        {
            Id = SeedIds.AuthorLeoId,
            Email = "leo.author@example.com",
            DisplayName = "Leo Martins",
            Bio = "Frontend systems and product craft.",
            Roles = [BlogRole.Author]
        };
        var editor = new User
        {
            Id = SeedIds.EditorId,
            Email = "erin.editor@example.com",
            DisplayName = "Erin Patel",
            Roles = [BlogRole.Editor]
        };
        var admin = new User
        {
            Id = SeedIds.AdminId,
            Email = "admin@example.com",
            DisplayName = "Platform Admin",
            Roles = [BlogRole.Admin]
        };

        var published = new Post
        {
            Title = "A Practical Guide to Editorial Workflows",
            Slug = "practical-guide-editorial-workflows",
            Excerpt = "How small teams can borrow newsroom review patterns without slowing down.",
            Body = "Editorial systems succeed when the workflow is explicit, reversible, and visible to everyone involved.",
            Status = PostStatus.Published,
            PublishedAt = DateTimeOffset.Parse("2026-04-18T10:00:00Z"),
            Author = maya,
            WorkflowItems =
            [
                new WorkflowHistory { To = PostStatus.Draft, ActorId = maya.Id, ActorName = maya.Email },
                new WorkflowHistory { From = PostStatus.Draft, To = PostStatus.InReview, ActorId = maya.Id, ActorName = maya.Email },
                new WorkflowHistory { From = PostStatus.InReview, To = PostStatus.Approved, ActorId = editor.Id, ActorName = editor.Email },
                new WorkflowHistory { From = PostStatus.Approved, To = PostStatus.Published, ActorId = editor.Id, ActorName = editor.Email }
            ],
            Comments =
            [
                new Comment { Body = "This made our review process click.", GuestName = "Ari", Status = CommentStatus.Approved },
                new Comment { Body = "Needs a source link?", GuestName = "Priya", Status = CommentStatus.Pending }
            ]
        };

        var inReview = new Post
        {
            Title = "Designing Author Pages That Feel Human",
            Slug = "designing-author-pages-that-feel-human",
            Excerpt = "Author pages should be more than a reverse-chronological list.",
            Body = "A useful author page combines credibility, voice, and a clear archive of published work.",
            Status = PostStatus.InReview,
            Author = leo,
            WorkflowItems =
            [
                new WorkflowHistory { To = PostStatus.Draft, ActorId = leo.Id, ActorName = leo.Email },
                new WorkflowHistory { From = PostStatus.Draft, To = PostStatus.InReview, ActorId = leo.Id, ActorName = leo.Email, Note = "Ready for review." }
            ]
        };

        db.Users.AddRange(maya, leo, editor, admin);
        db.Posts.AddRange(published, inReview);
        await db.SaveChangesAsync();
    }
}
