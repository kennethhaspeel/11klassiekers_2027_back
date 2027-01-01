using _11klassiekers_2027_back.DB;
using _11klassiekers_2027_back.Interfaces;
using _11klassiekers_2027_back.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace _11klassiekers_2027_back.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    
    public class AuthController : ControllerBase
    {
        private readonly IAuthProvider _authProvider;

        public AuthController(IAuthProvider authProvider)
        {
            _authProvider = authProvider;
        }

        [HttpPost(Name = "RegistratieAanvraag")]
        [AllowAnonymous]
        public async Task<IActionResult> RegistratieAanvraag([FromBody] Registratie_dto registratie)
        {
            var resultaat = await _authProvider.VerwerkAanvraag(registratie, CancellationToken.None);
            return resultaat != Guid.Empty ? Ok(new { id = resultaat }) : BadRequest(new { message = "Registratie mislukt" });
        }

        [HttpPost(Name = "BevestigRegistratie")]
        [AllowAnonymous]
        public async Task<IActionResult> BevestigRegistratie([FromBody] Verificatie_dto verificatie)
        {
            var resultaat = await _authProvider.VerwerkVerificatie(verificatie.AanvraagId, verificatie.Code, CancellationToken.None);
            return resultaat ? Ok(new { message = "Verificatie succesvol" }) : BadRequest(new { message = "Verificatie mislukt" });
        }

        [HttpPost(Name = "LoginAanvraag")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginAanvraag([FromBody] LoginAanvraag_dto login, CancellationToken cancellationToken)
        {
            _ = await _authProvider.VerwerkLoginAanvraag(login, CancellationToken.None);
            return  Ok();

        }

        [HttpPost(Name = "BevestigLogin")]
        [AllowAnonymous]
        public async Task<IActionResult> BevestigLogin([FromBody] Verificatie_dto verificatie)
        {
            var resultaat = await _authProvider.VerwerkLoginVerificatie(verificatie.AanvraagId, verificatie.Code, CancellationToken.None);
            if(resultaat == null || !resultaat.Bevestigd)
            {
                return BadRequest(new { message = "Login mislukt" });
            }

            var claims = new List<Claim>
               {
                    new Claim(ClaimTypes.NameIdentifier, resultaat.Id.ToString()),
                    new Claim(ClaimTypes.Name, resultaat.VoorNaam)
                };
            if (resultaat.IsAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            }
            var identity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,new ClaimsPrincipal(identity));

            return Ok(new { message = "Je bent ingelogd.", isAdmin= resultaat.IsAdmin });
        }

        [Authorize]
        [HttpGet(Name = "GetUser")]
        public async Task<IActionResult> GetUser()
        {
            if (User.Identity?.IsAuthenticated ?? false)
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if(string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }
                var user = await _authProvider.GetDeelnemerById(int.Parse(userId), CancellationToken.None);

                var userName = User.Identity.Name;
                var isAdmin = User.IsInRole("Admin");
                return Ok(new
                {
                    id = user.Id,
                    email = user.Email,
                    isAdmin,
                    user.Bevestigd,
                    ploegnaam = user.PloegNaam,
                    voornaam = user.VoorNaam,
                    achternaam = user.AchterNaam
                });
            }
            else
            {
                return Unauthorized();
            }
        }

        [Authorize]
        [HttpPost(Name ="Uitloggen")]
        public async Task<IActionResult> Uitloggen()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return NoContent();
        }

    }
}
