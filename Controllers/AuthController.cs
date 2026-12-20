using _11klassiekers_2027_back.Interfaces;
using _11klassiekers_2027_back.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost("registratieaanvraag")]
        public async Task<IActionResult> RegistratieAanvraag([FromBody] Registratie_dto registratie)
        {
            var resultaat = await _authProvider.VerwerkAanvraag(registratie, CancellationToken.None);
            return resultaat ? Ok(new { message = "Registratie succesvol" }) : BadRequest(new { message = "Registratie mislukt" });
        }

        [HttpPost("bevestigregistratie")]
        public async Task<IActionResult> BevestigRegistratie([FromBody] Verificatie_dto verificatie)
        {
            var resultaat = await _authProvider.VerwerkVerificatie(verificatie.AanvraagId, verificatie.Code, CancellationToken.None);
            return resultaat ? Ok(new { message = "Verificatie succesvol" }) : BadRequest(new { message = "Verificatie mislukt" });
        }
    }
}
