namespace BlogPlatform.Api.Domain;

public sealed class WorkflowHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PostId { get; set; }
    public Post? Post { get; set; }
    public PostStatus? From { get; set; }
    public PostStatus To { get; set; }
    public Guid ActorId { get; set; }
    public required string ActorName { get; set; }
    public string? Note { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
