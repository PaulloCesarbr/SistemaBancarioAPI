using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories
{
    public interface IContaRepository
    {
        Task<IEnumerable<Conta>> obterPorUsuarioIdAsync(int usuarioId);
        Task<Conta?> obterPorIdAsync(int id);
        Task<bool> existePorNumeroContaAsync(string numeroConta);
        Task adicionarAsync(Conta conta);
        Task atualizarAsync(Conta conta);
        Task removerAsync(Conta conta);
    }
}
