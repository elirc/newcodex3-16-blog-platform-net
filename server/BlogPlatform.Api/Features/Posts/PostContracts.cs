using BlogPlatform.Api.Domain;

namespace BlogPlatform.Api.Features.Posts;

public sealed record CreateDraftRequest(string Title, string Excerpt, string Body);
public sealed record TransitionPostRequest(WorkflowAction Action, string? Note);

public sealed record PublicPostResponse(
    Guid Id,
    string Slug,
    string Title,
    string Excerpt,
    DateTimeOffset? PublishedAt,
    AuthorSummary Author);

public sealed record AuthorSummary(Guid Id, string DisplayName, string? Bio);

public sealed record EditorialQueueItem(
    Guid Id,
    string Title,
    PostStatus Status,
    string AuthorName,
    DateTimeOffset UpdatedAt);
