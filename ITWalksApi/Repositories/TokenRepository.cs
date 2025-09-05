using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ITWalksApi.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly IConfiguration configurazione;
        public TokenRepository(IConfiguration configurazione)
        {
            this.configurazione = configurazione;
        }
        public string CreateJWTToken(IdentityUser user, List<string> ruoli)
        {
            //Create claims
            var claims = new List<Claim>();
            {
                claims.Add(new Claim(ClaimTypes.Email, user.Email));
                foreach(var ruolo in ruoli)
                {
                    claims.Add(new Claim(ClaimTypes.Role, ruolo));
                }
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configurazione["Jwt:Key"]));
                var credenziali =  new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var token = new JwtSecurityToken(
                    configurazione["Jwt:Issuer"],
                    configurazione["Jwt:Audience"],
                    claims,
                    expires: DateTime.Now.AddMinutes(10),
                    signingCredentials: credenziali);
                return new JwtSecurityTokenHandler().WriteToken(token);
            }  
        }
    }
}
