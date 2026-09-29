namespace BlogPlatform.Api.Domain;

public sealed class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Email { get; set; }
    public required string DisplayName { get; set; }
    public string? Bio { get; set; }
    public List<BlogRole> Roles { get; set; } = [BlogRole.Reader];
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<Post> Posts { get; set; } = [];
    public List<Comment> Comments { get; set; } = [];
}
