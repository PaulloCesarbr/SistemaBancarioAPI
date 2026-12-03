using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.Data;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories
{
    public class TransacaoRepository : ITransacaoRepository
    {
        private readonly AppDbContext _context;

        public TransacaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Transacao>> obterPorContaIdAsync(int contaId)
        {
            return await _context.Transacoes
                .Where(t => t.contaId == contaId)
                .OrderByDescending(t => t.dataHora)
                .ToListAsync();
        }

        public async Task adicionarAsync(Transacao transacao)
        {
            await _context.Transacoes.AddAsync(transacao);
            await _context.SaveChangesAsync();
        }
    }
}
