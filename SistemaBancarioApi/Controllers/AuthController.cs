using Microsoft.AspNetCore.Mvc;
using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Services;

namespace SistemaBancarioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> registrar([FromBody] RegistroUsuarioDTO dto)
        {
            try
            {
                var usuarioId = await _authService.registrarUsuarioAsync(dto);
                return StatusCode(201, new { mensagem = "Cliente cadastrado com sucesso!", usuarioId });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] LoginDTO dto)
        {
            try
            {
                var resultado = await _authService.autenticarUsuarioAsync(dto);
                return Ok(resultado);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { mensagem = ex.Message });
            }
        }
    }
}
