using SistemaBancarioAPI.DTOs;

namespace SistemaBancarioAPI.Services
{
    public interface IContaService
    {
        Task<IEnumerable<ContaResponseDTO>> listarContasDoUsuarioAsync(int usuarioId);
        Task<ContaResponseDTO> obterContaPorIdAsync(int contaId, int usuarioId);
        Task<ContaResponseDTO> criarContaAsync(CriarContaDTO dto, int usuarioId);
        Task<ContaResponseDTO> atualizarContaAsync(int contaId, AtualizarContaDTO dto, int usuarioId);
        Task deletarContaAsync(int contaId, int usuarioId);
    }
}
