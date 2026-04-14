using Alunos.Plataforma.Application.Interfaces;
using Alunos.Plataforma.Domain.Entities.Authentications;
using Microsoft.AspNetCore.Mvc;

namespace Alunos.Plataforma.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticationService _authService;

        public AuthController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User userLogin)
        {
            if (userLogin == null)
                return BadRequest("Dados de login inválidos");

            var result = await _authService.LoginUserAsync(true, userLogin);

            if (string.IsNullOrEmpty(result?.AccessToken))
                return Unauthorized(new
                {
                    message = result?.Message ?? "Usuário ou senha inválidos"
                });

            return Ok(result);
        }
    }
}