using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims; //para usar o JwtSecurityTokenHandler();
using JwtBearer.Models;

using System.Text; //para usar o encoding

using Microsoft.IdentityModel.Tokens; //para usar as outras funcoes que precisamos



namespace JwtBearer.Services;

public class TokenService
{
    public string Generate(User user)
    {
        //cria uma instancia do JwtSecurityTokenHandler
        var handler = new JwtSecurityTokenHandler();
        
        var key = Encoding.ASCII.GetBytes(Configuration.PrivateKey);
        
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256Signature
        );

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = GenerateClaims(user),
            SigningCredentials = credentials,
            Expires = DateTime.UtcNow.AddHours(2),
        };
        
        //gera um token
        var token = handler.CreateToken(tokenDescriptor);
        
        //gera uma string do token
        return handler.WriteToken(token);
        
    }

    private static ClaimsIdentity GenerateClaims(User user)
    {
        var ci = new ClaimsIdentity();
        ci.AddClaim(new Claim(ClaimTypes.Name, user.Email));

        foreach (var role in user.Roles)
        {
            ci.AddClaim(new Claim(ClaimTypes.Role, role));
        }
        
        ci.AddClaim(new Claim("Fruta", "Banana"));
        
        return ci;
    }
}