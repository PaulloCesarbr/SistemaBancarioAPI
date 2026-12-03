using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Services;

namespace SistemaBancarioAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TransacoesController : ControllerBase
    {
        private readonly ITransacaoService _transacaoService;

        public TransacoesController(ITransacaoService transacaoService)
        {
            _transacaoService = transacaoService;
        }

        private int obterUsuarioLogadoId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(claim!);
        }

        [HttpPost("depositar")]
        public async Task<IActionResult> depositar([FromBody] OperacaoDTO dto)
        {
            try
            {
                int usuarioId = obterUsuarioLogadoId();
                var resultado = await _transacaoService.realizarDepositoAsync(dto, usuarioId);
                return Ok(resultado);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
            catch (UnauthorizedAccessException ex) { return StatusCode(403, new { mensagem = ex.Message }); }
            catch (Exception ex) { return BadRequest(new { mensagem = ex.Message }); }
        }

        [HttpPost("sacar")]
        public async Task<IActionResult> sacar([FromBody] OperacaoDTO dto)
        {
            try
            {
                int usuarioId = obterUsuarioLogadoId();
                var resultado = await _transacaoService.realizarSaqueAsync(dto, usuarioId);
                return Ok(resultado);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
            catch (UnauthorizedAccessException ex) { return StatusCode(403, new { mensagem = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { mensagem = ex.Message }); }
        }

        [HttpGet("extrato/{contaId}")]
        public async Task<IActionResult> getExtrato(int contaId)
        {
            try
            {
                int usuarioId = obterUsuarioLogadoId();
                var extrato = await _transacaoService.obterExtratoAsync(contaId, usuarioId);
                return Ok(extrato);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
            catch (UnauthorizedAccessException ex) { return StatusCode(403, new { mensagem = ex.Message }); }
        }
    }
}
