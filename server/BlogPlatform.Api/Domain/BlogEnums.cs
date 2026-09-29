namespace BlogPlatform.Api.Domain;

public enum BlogRole
{
    Reader,
    Author,
    Editor,
    Admin
}

public enum PostStatus
{
    Draft,
    InReview,
    ChangesRequested,
    Approved,
    Published,
    Archived
}

public enum CommentStatus
{
    Pending,
    Approved,
    Rejected
}
