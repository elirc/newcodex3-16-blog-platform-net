namespace BlogPlatform.Api.Domain;

public sealed class Comment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PostId { get; set; }
    public Post? Post { get; set; }
    public Guid? AuthorId { get; set; }
    public User? Author { get; set; }
    public string? GuestName { get; set; }
    public required string Body { get; set; }
    public CommentStatus Status { get; set; } = CommentStatus.Pending;
    public Guid? ModeratedById { get; set; }
    public string? ModerationNote { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
