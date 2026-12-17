using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.Data;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> existePorEmailAsync(string email)
        {
            return await _context.Usuarios.AnyAsync(u => u.email == email);
        }

        public async Task<Usuario?> obterPorEmailESenhaHashAsync(string email, string senhaHash)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.email == email && u.senhaHash == senhaHash);
        }

        public async Task adicionarAsync(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
