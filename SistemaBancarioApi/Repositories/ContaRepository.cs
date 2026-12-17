using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.Data;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories
{
    public class ContaRepository : IContaRepository
    {
        private readonly AppDbContext _context;

        public ContaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Conta>> obterPorUsuarioIdAsync(int usuarioId)
        {
            return await _context.Contas
                .Where(c => c.usuarioId == usuarioId)
                .ToListAsync();
        }

        public async Task<Conta?> obterPorIdAsync(int id)
        {
            return await _context.Contas
                .Include(c => c.transacoes)
                .FirstOrDefaultAsync(c => c.id == id);
        }

        public async Task<bool> existePorNumeroContaAsync(string numeroConta)
        {
            return await _context.Contas.AnyAsync(c => c.numeroConta == numeroConta);
        }

        public async Task adicionarAsync(Conta conta)
        {
            await _context.Contas.AddAsync(conta);
            await _context.SaveChangesAsync();
        }

        public async Task atualizarAsync(Conta conta)
        {
            _context.Contas.Update(conta);
            await _context.SaveChangesAsync();
        }

        public async Task removerAsync(Conta conta)
        {
            _context.Contas.Remove(conta);
            await _context.SaveChangesAsync();
        }
    }
}
