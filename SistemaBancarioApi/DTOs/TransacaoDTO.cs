using System.ComponentModel.DataAnnotations;

namespace SistemaBancarioAPI.DTOs
{
    public class OperacaoDTO
    {
        [Required]
        public int contaId { get; set; }

        [Required, Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal valor { get; set; }
    }

    public class TransacaoResponseDTO
    {
        public int id { get; set; }
        public string tipo { get; set; } = string.Empty;
        public decimal valor { get; set; }
        public decimal taxaAplicada { get; set; }
        public DateTime dataHora { get; set; }
        public decimal novoSaldo { get; set; }
    }
}
