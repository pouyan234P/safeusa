using safeusa.domain;

namespace safeusa.application.Contracts
{
    /// <summary>Creates the JWT the app sends with every request (Authorization: Bearer ...).</summary>
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAtUtc) Create(User user, IEnumerable<string> roles);
    }
}
