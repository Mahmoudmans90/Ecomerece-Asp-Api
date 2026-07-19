using Ecomerece.Application.Contructs;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ecomerece.Application.Services
{
    internal class TokenServices (IOptions<JwtSettings> options): ITokenServices
    {
        private readonly JwtSettings jwtSettings = options.Value; 
        public string CreateToken(string UserId, string email, string userName, IEnumerable<string> Roles)
        {
            var Claims = new List<Claim>()
            {
                new(ClaimTypes.NameIdentifier, UserId),
                new(ClaimTypes.Email, email),
                new(ClaimTypes.Name, userName),
            };
            Claims.AddRange(Roles.Select(r=>new Claim(ClaimTypes.Role, r)));
            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey));
            var creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
            var Token = new JwtSecurityToken(
                issuer:jwtSettings.Issuer,
                audience:jwtSettings.Audiance,
                claims:Claims,
                expires:DateTime.Now.AddMinutes(jwtSettings.ExpirationIn),
                signingCredentials:creds
                );
            return new JwtSecurityTokenHandler().WriteToken(Token);
        }
    }

    public class JwtSettings
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audiance { get; set; } = default!;
        public int ExpirationIn { get; set; }
    }
}