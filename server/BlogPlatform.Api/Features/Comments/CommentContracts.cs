namespace BlogPlatform.Api.Features.Comments;

public sealed record SubmitCommentRequest(Guid PostId, string Body, string? GuestName);
public sealed record ModerateCommentRequest(string Decision, string? Note);
