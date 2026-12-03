using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaBancarioAPI.Models
{
    public class Transacao
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string tipo { get; set; } = string.Empty; // "Saque" ou "Deposito"

        [Column(TypeName = "decimal(18,2)")]
        public decimal valor { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal taxaAplicada { get; set; }

        public DateTime dataHora { get; set; } = DateTime.Now;

        public int contaId { get; set; }
        public Conta? conta { get; set; }
    }
}
