using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using safeusa.application.Contracts;
using safeusa.domain;

namespace safeusa.Persistence.Auth
{
    public class JwtTokenService : ITokenService
    {
        private readonly SymmetricSecurityKey _key;
        private readonly TimeSpan _lifetime;

        public JwtTokenService(IConfiguration config)
        {
            var secret = config["appSetting:Token"];
            if (string.IsNullOrWhiteSpace(secret) || secret.Length < 32)
                throw new InvalidOperationException("appSetting:Token must be at least 32 characters. Put a long random key in User Secrets.");

            _key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secret));       // same key Program.cs validates with
            _lifetime = TimeSpan.FromDays(int.TryParse(config["appSetting:TokenDays"], out var days) ? days : 7);
        }

        public (string Token, DateTime ExpiresAtUtc) Create(User user, IEnumerable<string> roles)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),      // controllers read the user ID from this
                new(ClaimTypes.Name, user.UserName ?? ""),
                new(ClaimTypes.Email, user.Email ?? ""),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));   // [Authorize(Policy = "RequireAdminRole")] reads these

            var expires = DateTime.UtcNow.Add(_lifetime);
            var token = new JwtSecurityToken(
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expires,
                signingCredentials: new SigningCredentials(_key, SecurityAlgorithms.HmacSha256));

            return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }
    }
}
