using BlogPlatform.Api.Features.Auth;

namespace BlogPlatform.Api.Features.Posts;

public static class PostEndpoints
{
    public static IEndpointRouteBuilder MapPostEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/posts").WithTags("Posts");

        group.MapGet("/public", async (PostService service, CancellationToken cancellationToken) =>
            Results.Ok(new { posts = await service.ListPublicPostsAsync(cancellationToken) }));

        group.MapGet("/authors/{authorId:guid}", async (Guid authorId, PostService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.GetAuthorPageAsync(authorId, cancellationToken)));

        group.MapGet("/editorial-queue", async (HttpContext context, PostService service, CancellationToken cancellationToken) =>
            Results.Ok(new { posts = await service.ListEditorialQueueAsync(context.CurrentUser(), cancellationToken) }));

        group.MapPost("/drafts", async (CreateDraftRequest request, HttpContext context, PostService service, CancellationToken cancellationToken) =>
            Results.Created("/api/posts/drafts", new { post = await service.CreateDraftAsync(context.CurrentUser(), request, cancellationToken) }));

        group.MapPost("/{postId:guid}/transitions", async (Guid postId, TransitionPostRequest request, HttpContext context, PostService service, CancellationToken cancellationToken) =>
            Results.Ok(new { post = await service.TransitionAsync(context.CurrentUser(), postId, request, cancellationToken) }));

        return app;
    }
}
