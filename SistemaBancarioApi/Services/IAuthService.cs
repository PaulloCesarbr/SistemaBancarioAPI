using SistemaBancarioAPI.DTOs;

namespace SistemaBancarioAPI.Services
{
    public interface IAuthService
    {
        Task<int> registrarUsuarioAsync(RegistroUsuarioDTO dto);
        Task<object> autenticarUsuarioAsync(LoginDTO dto);
    }
}
