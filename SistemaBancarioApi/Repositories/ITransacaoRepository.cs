using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories
{
    public interface ITransacaoRepository
    {
        Task<IEnumerable<Transacao>> obterPorContaIdAsync(int contaId);
        Task adicionarAsync(Transacao transacao);
    }
}
