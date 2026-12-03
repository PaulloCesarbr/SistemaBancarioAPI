using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Conta> Contas { get; set; }
        public DbSet<Transacao> Transacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.email)
                .IsUnique();

            modelBuilder.Entity<Conta>()
                .HasIndex(c => c.numeroConta)
                .IsUnique();
        }
    }
}
