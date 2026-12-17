using System.Security.Cryptography;
using System.Text;
using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Models;
using SistemaBancarioAPI.Repositories;

namespace SistemaBancarioAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly TokenService _tokenService;

        public AuthService(IUsuarioRepository usuarioRepository, TokenService tokenService)
        {
            _usuarioRepository = usuarioRepository;
            _tokenService = tokenService;
        }

        public async Task<int> registrarUsuarioAsync(RegistroUsuarioDTO dto)
        {
            if (await _usuarioRepository.existePorEmailAsync(dto.email))
                throw new InvalidOperationException("E-mail já cadastrado.");

            var usuario = new Usuario
            {
                nome = dto.nome,
                email = dto.email,
                senhaHash = gerarHash(dto.senha),
                perfil = "Cliente"
            };

            await _usuarioRepository.adicionarAsync(usuario);
            return usuario.id;
        }

        public async Task<object> autenticarUsuarioAsync(LoginDTO dto)
        {
            var senhaHash = gerarHash(dto.senha);
            var usuario = await _usuarioRepository.obterPorEmailESenhaHashAsync(dto.email, senhaHash);

            if (usuario == null)
                throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

            var token = _tokenService.gerarToken(usuario);

            return new
            {
                token = token,
                usuario = new { usuario.id, usuario.nome, usuario.email, usuario.perfil }
            };
        }

        private string gerarHash(string senha)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(senha));
            return Convert.ToBase64String(bytes);
        }
    }
}
