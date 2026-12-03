using System.ComponentModel.DataAnnotations;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.DTOs
{
    public class CriarContaDTO
    {
        [Required]
        public string numeroConta { get; set; } = string.Empty;

        [Required]
        public TipoConta tipoConta { get; set; }

        public decimal saldoInicial { get; set; } = 0;
    }

    public class AtualizarContaDTO
    {
        [Required]
        public TipoConta tipoConta { get; set; }
    }

    public class ContaResponseDTO
    {
        public int id { get; set; }
        public string numeroConta { get; set; } = string.Empty;
        public string tipoConta { get; set; } = string.Empty;
        public decimal saldo { get; set; }
        public int usuarioId { get; set; }
    }
}
