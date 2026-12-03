using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Models;
using SistemaBancarioAPI.Repositories;

namespace SistemaBancarioAPI.Services
{
    public class TransacaoService : ITransacaoService
    {
        private readonly IContaRepository _contaRepository;
        private readonly ITransacaoRepository _transacaoRepository;

        public TransacaoService(IContaRepository contaRepository, ITransacaoRepository transacaoRepository)
        {
            _contaRepository = contaRepository;
            _transacaoRepository = transacaoRepository;
        }

        public async Task<TransacaoResponseDTO> realizarDepositoAsync(OperacaoDTO dto, int usuarioId)
        {
            var conta = await _contaRepository.obterPorIdAsync(dto.contaId);
            if (conta == null)
                throw new KeyNotFoundException("Conta não encontrada.");

            if (conta.usuarioId != usuarioId)
                throw new UnauthorizedAccessException("Acesso negado: esta conta pertence a outro cliente.");

            conta.saldo += dto.valor;

            var transacao = new Transacao
            {
                tipo = "Deposito",
                valor = dto.valor,
                taxaAplicada = 0,
                contaId = conta.id,
                dataHora = DateTime.Now
            };

            await _contaRepository.atualizarAsync(conta);
            await _transacaoRepository.adicionarAsync(transacao);

            return new TransacaoResponseDTO
            {
                id = transacao.id,
                tipo = transacao.tipo,
                valor = transacao.valor,
                taxaAplicada = transacao.taxaAplicada,
                dataHora = transacao.dataHora,
                novoSaldo = conta.saldo
            };
        }

        public async Task<TransacaoResponseDTO> realizarSaqueAsync(OperacaoDTO dto, int usuarioId)
        {
            var conta = await _contaRepository.obterPorIdAsync(dto.contaId);
            if (conta == null)
                throw new KeyNotFoundException("Conta não encontrada.");

            if (conta.usuarioId != usuarioId)
                throw new UnauthorizedAccessException("Acesso negado: esta conta pertence a outro cliente.");

            // Regra de Negócio: Cálculo da taxa por tipo de conta
            decimal taxa = calcularTaxaSaque(conta.tipoConta, dto.valor);
            decimal valorTotalDebito = dto.valor + taxa;

            if (conta.saldo < valorTotalDebito)
                throw new InvalidOperationException($"Saldo insuficiente. Necessário: R$ {valorTotalDebito:F2} (Valor: R$ {dto.valor:F2} + Taxa: R$ {taxa:F2}).");

            conta.saldo -= valorTotalDebito;

            var transacao = new Transacao
            {
                tipo = "Saque",
                valor = dto.valor,
                taxaAplicada = taxa,
                contaId = conta.id,
                dataHora = DateTime.Now
            };

            await _contaRepository.atualizarAsync(conta);
            await _transacaoRepository.adicionarAsync(transacao);

            return new TransacaoResponseDTO
            {
                id = transacao.id,
                tipo = transacao.tipo,
                valor = transacao.valor,
                taxaAplicada = transacao.taxaAplicada,
                dataHora = transacao.dataHora,
                novoSaldo = conta.saldo
            };
        }

        public async Task<IEnumerable<TransacaoResponseDTO>> obterExtratoAsync(int contaId, int usuarioId)
        {
            var conta = await _contaRepository.obterPorIdAsync(contaId);
            if (conta == null)
                throw new KeyNotFoundException("Conta não encontrada.");

            if (conta.usuarioId != usuarioId)
                throw new UnauthorizedAccessException("Acesso negado.");

            var transacoes = await _transacaoRepository.obterPorContaIdAsync(contaId);
            return transacoes.Select(t => new TransacaoResponseDTO
            {
                id = t.id,
                tipo = t.tipo,
                valor = t.valor,
                taxaAplicada = t.taxaAplicada,
                dataHora = t.dataHora,
                novoSaldo = conta.saldo
            });
        }

        private decimal calcularTaxaSaque(TipoConta tipoConta, decimal valorSaque)
        {
            return tipoConta switch
            {
                TipoConta.Corrente => 5.00m,               // Taxa fixa de R$ 5,00
                TipoConta.Poupanca => 0.00m,               // Isento de taxa
                TipoConta.Empresarial => valorSaque * 0.02m, // 2% sobre o valor sacado
                _ => 0.00m
            };
        }
    }
}
