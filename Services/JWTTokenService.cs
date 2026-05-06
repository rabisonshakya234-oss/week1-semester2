using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
namespace week1.Services
{
    public class JWTTokenService (IConfiguration config)
    { 
        public string GenerateToken()
        {
            var tokenObj = new JwtSecurityToken(
                issuer: config["Jwt:issuer"],
                audience: config["Jwt:Audience"],
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Secretkey"])), SecurityAlgorithms.HmacSha256));
            string token = new JwtSecurityTokenHandler().WriteToken(tokenObj);
            return token;
        }
    }
}