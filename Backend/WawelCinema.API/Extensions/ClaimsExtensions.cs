using System.Security.Claims;

namespace WawelCinema.Extensions;

public static class ClaimsExtensions {
    public static string? GetUsername(this ClaimsPrincipal user) => user.Claims.SingleOrDefault(x => x.Type == ClaimTypes.GivenName)?.Value;
}