namespace BlogPlatform.Api.Domain;

public sealed class Post
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Slug { get; set; }
    public required string Title { get; set; }
    public required string Excerpt { get; set; }
    public required string Body { get; set; }
    public PostStatus Status { get; set; } = PostStatus.Draft;
    public Guid AuthorId { get; set; }
    public User? Author { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public string? ReviewNotes { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<WorkflowHistory> WorkflowItems { get; set; } = [];
    public List<Comment> Comments { get; set; } = [];
}
