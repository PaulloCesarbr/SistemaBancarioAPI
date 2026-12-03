using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.Data;
using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Models;
using SistemaBancarioAPI.Services;

namespace SistemaBancarioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public AuthController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> registrar([FromBody] RegistroUsuarioDTO dto)
        {
            if (await _context.Usuarios.AnyAsync(u => u.email == dto.email))
                return BadRequest(new { mensagem = "E-mail já cadastrado." });

            var usuario = new Usuario
            {
                nome = dto.nome,
                email = dto.email,
                senhaHash = gerarHash(dto.senha),
                perfil = "Cliente"
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return StatusCode(201, new { mensagem = "Cliente cadastrado com sucesso!", usuarioId = usuario.id });
        }

        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] LoginDTO dto)
        {
            var senhaHash = gerarHash(dto.senha);
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.email == dto.email && u.senhaHash == senhaHash);

            if (usuario == null)
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

            var token = _tokenService.gerarToken(usuario);

            return Ok(new
            {
                token = token,
                usuario = new { usuario.id, usuario.nome, usuario.email, usuario.perfil }
            });
        }

        private string gerarHash(string senha)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(senha));
            return Convert.ToBase64String(bytes);
        }
    }
}
