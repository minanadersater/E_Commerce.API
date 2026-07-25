using E_Commerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class TokenServices(IOptions<JWTSettings>options) : ITokenServices
    {
        private readonly JWTSettings settings = options.Value;
        public string CreateToken(string userId, string email, string userName, IEnumerable<string> roles)
        {
            var Claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, userName),
            };
            Claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecretKey));

            var credentials = new SigningCredentials(Key,SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: settings.Issuer,
                audience: settings.Audienc,
                claims: Claims,
                expires: DateTime.Now.AddMinutes(settings.ExpirationMinutes),
                signingCredentials:credentials

                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    } 
    public class JWTSettings
    {
        public String SecretKey { get; set; } = default;
        public String Issuer { get; set; } = default;
        public String Audienc { get; set; } = default;
        public int ExpirationMinutes { get; set; } = 60;
    }
}
