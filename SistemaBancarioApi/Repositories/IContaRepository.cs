using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories
{
    public interface IContaRepository
    {
        Task<IEnumerable<Conta>> obterPorUsuarioIdAsync(int usuarioId);
        Task<Conta?> obterPorIdAsync(int id);
        Task adicionarAsync(Conta conta);
        Task atualizarAsync(Conta conta);
        Task removerAsync(Conta conta);
    }
}
