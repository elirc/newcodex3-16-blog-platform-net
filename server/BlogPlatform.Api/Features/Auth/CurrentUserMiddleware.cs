using BlogPlatform.Api.Domain;

namespace BlogPlatform.Api.Features.Auth;

public sealed class CurrentUserMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var idHeader = context.Request.Headers["x-user-id"].FirstOrDefault();
        var email = context.Request.Headers["x-user-email"].FirstOrDefault() ?? "editor@example.com";
        var rolesHeader = context.Request.Headers["x-user-roles"].FirstOrDefault() ?? "Editor";

        var id = Guid.TryParse(idHeader, out var parsed) ? parsed : SeedIds.EditorId;
        var roles = rolesHeader
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(role => Enum.TryParse<BlogRole>(role, ignoreCase: true, out var parsedRole) ? parsedRole : BlogRole.Reader)
            .ToHashSet();

        context.Items[nameof(CurrentUser)] = new CurrentUser(id, email, roles);
        await next(context);
    }
}

public static class HttpContextUserExtensions
{
    public static CurrentUser CurrentUser(this HttpContext context)
    {
        return context.Items[nameof(CurrentUser)] as CurrentUser
            ?? throw new InvalidOperationException("Current user was not attached to the request.");
    }

    public static IResult RequireRole(this HttpContext context, params BlogRole[] roles)
    {
        return context.CurrentUser().HasAnyRole(roles)
            ? Results.Empty
            : Results.Json(new { error = "INSUFFICIENT_ROLE", requiredRoles = roles.Select(role => role.ToString()) }, statusCode: StatusCodes.Status403Forbidden);
    }
}

public static class SeedIds
{
    public static readonly Guid AuthorMayaId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid AuthorLeoId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid EditorId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid AdminId = Guid.Parse("44444444-4444-4444-4444-444444444444");
}
