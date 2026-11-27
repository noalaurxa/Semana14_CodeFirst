using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
namespace CodeFirst.Semana14.Api.Services;
public class TokenService(IConfiguration configuration) : ITokenService
{
 public string CreateToken(string username,string role) { var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)); var creds=new SigningCredentials(key,SecurityAlgorithms.HmacSha256); var token=new JwtSecurityToken(configuration["Jwt:Issuer"],configuration["Jwt:Audience"],[new Claim(ClaimTypes.Name,username),new Claim(ClaimTypes.Role,role)],expires:DateTime.UtcNow.AddMinutes(60),signingCredentials:creds); return new JwtSecurityTokenHandler().WriteToken(token); }
}
