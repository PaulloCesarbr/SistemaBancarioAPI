using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Models;
using SistemaBancarioAPI.Repositories;

namespace SistemaBancarioAPI.Services
{
    public class ContaService : IContaService
    {
        private readonly IContaRepository _contaRepository;

        public ContaService(IContaRepository contaRepository)
        {
            _contaRepository = contaRepository;
        }

        public async Task<IEnumerable<ContaResponseDTO>> listarContasDoUsuarioAsync(int usuarioId)
        {
            var contas = await _contaRepository.obterPorUsuarioIdAsync(usuarioId);
            return contas.Select(c => mapearParaDTO(c));
        }

        public async Task<ContaResponseDTO> obterContaPorIdAsync(int contaId, int usuarioId)
        {
            var conta = await _contaRepository.obterPorIdAsync(contaId);
            if (conta == null)
                throw new KeyNotFoundException("Conta não encontrada.");

            if (conta.usuarioId != usuarioId)
                throw new UnauthorizedAccessException("Você não tem permissão para acessar esta conta.");

            return mapearParaDTO(conta);
        }

        public async Task<ContaResponseDTO> criarContaAsync(CriarContaDTO dto, int usuarioId)
        {
            if (await _contaRepository.existePorNumeroContaAsync(dto.numeroConta))
                throw new InvalidOperationException("Já existe uma conta cadastrada com este número.");

            if (dto.saldoInicial < 0)
                throw new InvalidOperationException("O saldo inicial não pode ser negativo.");

            var novaConta = new Conta
            {
                numeroConta = dto.numeroConta,
                tipoConta = dto.tipoConta,
                saldo = dto.saldoInicial,
                usuarioId = usuarioId
            };

            await _contaRepository.adicionarAsync(novaConta);
            return mapearParaDTO(novaConta);
        }

        public async Task<ContaResponseDTO> atualizarContaAsync(int contaId, AtualizarContaDTO dto, int usuarioId)
        {
            var conta = await _contaRepository.obterPorIdAsync(contaId);
            if (conta == null)
                throw new KeyNotFoundException("Conta não encontrada.");

            if (conta.usuarioId != usuarioId)
                throw new UnauthorizedAccessException("Acesso negado a esta conta.");

            conta.tipoConta = dto.tipoConta;
            await _contaRepository.atualizarAsync(conta);

            return mapearParaDTO(conta);
        }

        public async Task deletarContaAsync(int contaId, int usuarioId)
        {
            var conta = await _contaRepository.obterPorIdAsync(contaId);
            if (conta == null)
                throw new KeyNotFoundException("Conta não encontrada.");

            if (conta.usuarioId != usuarioId)
                throw new UnauthorizedAccessException("Acesso negado a esta conta.");

            if (conta.saldo > 0)
                throw new InvalidOperationException("Não é possível encerrar uma conta com saldo positivo.");

            await _contaRepository.removerAsync(conta);
        }

        private static ContaResponseDTO mapearParaDTO(Conta c) => new ContaResponseDTO
        {
            id = c.id,
            numeroConta = c.numeroConta,
            tipoConta = c.tipoConta.ToString(),
            saldo = c.saldo,
            usuarioId = c.usuarioId
        };
    }
}
