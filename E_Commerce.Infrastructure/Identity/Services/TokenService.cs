using E_Commerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Identity.Services
{
    internal class TokenService : ITokenService
    {
        private readonly JwtSettings _jwtOptions;

        public TokenService(IOptions<JwtSettings> jwtOptions)
        {
            _jwtOptions = jwtOptions.Value;
        }
        public string GenerateToken(string userId, string email, string userName, IReadOnlyList<string> roles)
        {
            // Claims
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier , userId),
                new Claim(ClaimTypes.Email , email),
                new Claim(ClaimTypes.Name , userName)
            };

            claims.AddRange(roles.Select(r=> new Claim(ClaimTypes.Role, r)));

            // Signin Credentials [secret key , security alo]
            var secretKey = _jwtOptions.SecretKey;

            if(string.IsNullOrWhiteSpace(secretKey))
                throw new InvalidOperationException("JWT Secret Key Is Missing");

            if(secretKey.Length < 32)
                throw new InvalidOperationException("JWT Secret Key Is Too Short");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // issuer + audience + expiration

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,// create token
                audience: _jwtOptions.Audience,
                claims: claims,
                notBefore:DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationInMinutes),
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class JwtSettings
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationInMinutes { get; set; } = 30;
    }
}
