using ApiAppMySQL.Core.Domain.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiAppMySQL.Core.Services
{
    public class UtilitiesService
    {

        private readonly IConfiguration _configuration;

        public UtilitiesService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateJwtToken(User user)
        {

            var securityKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8
                .GetBytes(_configuration["JwtSettings:SecretKey"]!));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            try
            {
                var jwtConfig = new JwtSecurityToken(
                    claims: CreateClaims(user, "user"),
                    expires: DateTime.UtcNow.AddMinutes(360),
                    signingCredentials: credentials
                    );
                return new JwtSecurityTokenHandler().WriteToken(jwtConfig);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return string.Empty;
            }
        }


        public Claim[] CreateClaims(User user, string role)
        {
            return [
                new Claim("id", user.Id.ToString()),
                new Claim("fullname", user.FullName),
                new Claim("role", role),
                ];
        }

    }
}
