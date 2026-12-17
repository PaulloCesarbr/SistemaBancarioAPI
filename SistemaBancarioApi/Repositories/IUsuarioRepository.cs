using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories
{
    public interface IUsuarioRepository
    {
        Task<bool> existePorEmailAsync(string email);
        Task<Usuario?> obterPorEmailESenhaHashAsync(string email, string senhaHash);
        Task adicionarAsync(Usuario usuario);
    }
}
