using System.ComponentModel.DataAnnotations;

namespace SistemaBancarioAPI.DTOs
{
    public class RegistroUsuarioDTO
    {
        [Required]
        public string nome { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string senha { get; set; } = string.Empty;
    }

    public class LoginDTO
    {
        [Required, EmailAddress]
        public string email { get; set; } = string.Empty;

        [Required]
        public string senha { get; set; } = string.Empty;
    }
}
