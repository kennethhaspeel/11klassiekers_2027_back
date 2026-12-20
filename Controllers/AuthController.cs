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
            // Implement login logic here
            return Ok(new { message = "Login successful" });
        }

        [HttpPost("bevestigregistratie")]
        public async Task<IActionResult> BevestigRegistratie([FromBody] Guid AanvraagId)
        {
            // Implement login logic here
            return Ok(new { message = "Login successful" });
        }
    }
}
