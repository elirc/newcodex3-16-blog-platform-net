using BlogPlatform.Api.Domain;

namespace BlogPlatform.Api.Features.Auth;

public sealed record CurrentUser(Guid Id, string Email, IReadOnlySet<BlogRole> Roles)
{
    public bool HasAnyRole(params BlogRole[] roles)
    {
        return roles.Any(Roles.Contains);
    }
}
