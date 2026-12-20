using _11klassiekers_2027_back.Interfaces;
using _11klassiekers_2027_back.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _11klassiekers_2027_back.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IAuthProvider _authProvider;

        public AuthController(IAuthProvider authProvider)
        {
            _authProvider = authProvider;
        }

        [HttpPost(Name = "RegistratieAanvraag")]
        public async Task<IActionResult> RegistratieAanvraag([FromBody] Registratie_dto registratie)
        {
            var resultaat = await _authProvider.VerwerkAanvraag(registratie, CancellationToken.None);
            return resultaat != Guid.Empty ? Ok(new { id = resultaat }) : BadRequest(new { message = "Registratie mislukt" });
        }

        [HttpPost(Name = "BevestigRegistratie")]
        public async Task<IActionResult> BevestigRegistratie([FromBody] Verificatie_dto verificatie)
        {
            var resultaat = await _authProvider.VerwerkVerificatie(verificatie.AanvraagId, verificatie.Code, CancellationToken.None);
            return resultaat ? Ok(new { message = "Verificatie succesvol" }) : BadRequest(new { message = "Verificatie mislukt" });
        }
    }
}
