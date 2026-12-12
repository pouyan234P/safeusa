using System.Security.Claims;

namespace safeusa.api.Extensions
{
    public static class claimsPrincipalExtensions
    {
        /// <summary>The logged-in user's ID, from the JWT token. Never take the user ID from the URL or body.</summary>
        public static int GetUserId(this ClaimsPrincipal user) =>
            int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
                ? id
                : throw new UnauthorizedAccessException();
    }
}
