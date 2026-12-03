using System.ComponentModel.DataAnnotations;

namespace SistemaBancarioAPI.Models
{
    public class Usuario
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string nome { get; set; } = string.Empty;

        [Required]
        public string email { get; set; } = string.Empty;

        [Required]
        public string senhaHash { get; set; } = string.Empty;

        public string perfil { get; set; } = "Cliente"; // Cliente ou Admin
    }
}
