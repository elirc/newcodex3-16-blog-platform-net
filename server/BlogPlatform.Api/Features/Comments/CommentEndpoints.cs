using BlogPlatform.Api.Features.Auth;

namespace BlogPlatform.Api.Features.Comments;

public static class CommentEndpoints
{
    public static IEndpointRouteBuilder MapCommentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/comments").WithTags("Comments");

        group.MapPost("/", async (SubmitCommentRequest request, HttpContext context, CommentService service, CancellationToken cancellationToken) =>
        {
            var actor = context.Items.TryGetValue(nameof(CurrentUser), out var value) ? value as CurrentUser : null;
            var comment = await service.SubmitAsync(actor, request, cancellationToken);
            return Results.Accepted(value: new { comment, status = "queued_for_moderation" });
        });

        group.MapGet("/moderation-queue", async (HttpContext context, CommentService service, CancellationToken cancellationToken) =>
            Results.Ok(new { comments = await service.ListModerationQueueAsync(context.CurrentUser(), cancellationToken) }));

        group.MapPost("/{commentId:guid}/moderate", async (Guid commentId, ModerateCommentRequest request, HttpContext context, CommentService service, CancellationToken cancellationToken) =>
            Results.Ok(new { comment = await service.ModerateAsync(context.CurrentUser(), commentId, request, cancellationToken) }));

        return app;
    }
}
