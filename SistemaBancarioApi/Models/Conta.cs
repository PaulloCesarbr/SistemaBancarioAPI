using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaBancarioAPI.Models
{
    public class Conta
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string numeroConta { get; set; } = string.Empty;

        [Required]
        public TipoConta tipoConta { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal saldo { get; set; }

        public int usuarioId { get; set; }
        public Usuario? usuario { get; set; }

        public ICollection<Transacao> transacoes { get; set; } = new List<Transacao>();
    }
}
