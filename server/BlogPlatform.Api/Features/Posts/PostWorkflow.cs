using BlogPlatform.Api.Domain;

namespace BlogPlatform.Api.Features.Posts;

public enum WorkflowAction
{
    Submit,
    RequestChanges,
    Approve,
    Publish,
    Archive,
    RestoreDraft
}

public sealed record WorkflowTransition(IReadOnlySet<PostStatus> From, PostStatus To, IReadOnlySet<BlogRole> Roles);

public static class PostWorkflow
{
    private static readonly IReadOnlyDictionary<WorkflowAction, WorkflowTransition> Transitions =
        new Dictionary<WorkflowAction, WorkflowTransition>
        {
            [WorkflowAction.Submit] = new([PostStatus.Draft, PostStatus.ChangesRequested], PostStatus.InReview, [BlogRole.Author, BlogRole.Admin]),
            [WorkflowAction.RequestChanges] = new([PostStatus.InReview], PostStatus.ChangesRequested, [BlogRole.Editor, BlogRole.Admin]),
            [WorkflowAction.Approve] = new([PostStatus.InReview], PostStatus.Approved, [BlogRole.Editor, BlogRole.Admin]),
            [WorkflowAction.Publish] = new([PostStatus.Approved], PostStatus.Published, [BlogRole.Editor, BlogRole.Admin]),
            [WorkflowAction.Archive] = new([PostStatus.Published], PostStatus.Archived, [BlogRole.Editor, BlogRole.Admin]),
            [WorkflowAction.RestoreDraft] = new([PostStatus.Archived], PostStatus.Draft, [BlogRole.Admin])
        };

    public static PostStatus Next(PostStatus current, WorkflowAction action, IReadOnlySet<BlogRole> actorRoles)
    {
        var transition = Transitions[action];

        if (!transition.From.Contains(current))
        {
            throw new InvalidOperationException($"Cannot {action} a post from {current}.");
        }

        if (!transition.Roles.Any(actorRoles.Contains))
        {
            throw new UnauthorizedAccessException($"Current user cannot perform {action}.");
        }

        return transition.To;
    }
}
