using SistemaBancarioAPI.DTOs;

namespace SistemaBancarioAPI.Services
{
    public interface ITransacaoService
    {
        Task<TransacaoResponseDTO> realizarDepositoAsync(OperacaoDTO dto, int usuarioId);
        Task<TransacaoResponseDTO> realizarSaqueAsync(OperacaoDTO dto, int usuarioId);
        Task<IEnumerable<TransacaoResponseDTO>> obterExtratoAsync(int contaId, int usuarioId);
    }
}
