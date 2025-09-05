using ITWalksApi.Modelli.DTO;
using ITWalksApi.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ITWalksApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly ITokenRepository tokenRepository;
        public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
        }
        //Post: /api/Auth/Registrazione
        [HttpPost]
        [Route("Registrazione")]
        public async Task<IActionResult> Registrazione([FromBody] RichiestaRegistrazioneDto registrazioneDto)
        {
            var identityUser = new IdentityUser
            {
                UserName = registrazioneDto.Username,
                Email = registrazioneDto.Username
            };
            var identitaUtente = await userManager.CreateAsync(identityUser, registrazioneDto.Password);
            if (identitaUtente.Succeeded)
            {
                //Aggiungi Ruolo a questo utente
                if (registrazioneDto.Ruoli != null && registrazioneDto.Ruoli.Any())
                {
                    foreach (var ruolo in registrazioneDto.Ruoli)
                    {
                        await userManager.AddToRoleAsync(identityUser, ruolo);
                    }
                }
                return Ok("Registrazione avvenuta con successo.");
            }
            else
            {
                return BadRequest(identitaUtente.Errors);
            }
        }
        //Post: /api/Auth/Login
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            var user = await userManager.FindByEmailAsync(loginRequestDto.Username);
            if(user !=null)
            {
               var richiestacheckpassword = await userManager.CheckPasswordAsync(user, loginRequestDto.Password);
                if(richiestacheckpassword)
                {
                    //Ottieni ruoli per questo utente
                    var ruoli = await userManager.GetRolesAsync(user);
                    if(ruoli != null)
                    {
                        var jwtToken = tokenRepository.CreateJWTToken(user, ruoli.ToList());
                        //Creazione Token
                        var risponsta = new LoginRispostaDto
                        {
                            JwtToken = jwtToken
                        };
                        return Ok(risponsta);
                    }
                }
            }
            return BadRequest("Utente non trovato o password errata.");
        }

    }
}
