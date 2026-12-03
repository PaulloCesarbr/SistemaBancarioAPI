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
    public class ContasController : ControllerBase
    {
        private readonly IContaService _contaService;

        public ContasController(IContaService contaService)
        {
            _contaService = contaService;
        }

        private int obterUsuarioLogadoId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(claim!);
        }

        [HttpGet]
        public async Task<IActionResult> getMinhasContas()
        {
            int usuarioId = obterUsuarioLogadoId();
            var contas = await _contaService.listarContasDoUsuarioAsync(usuarioId);
            return Ok(contas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getContaPorId(int id)
        {
            try
            {
                int usuarioId = obterUsuarioLogadoId();
                var conta = await _contaService.obterContaPorIdAsync(id, usuarioId);
                return Ok(conta);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
            catch (UnauthorizedAccessException ex) { return StatusCode(403, new { mensagem = ex.Message }); }
        }

        [HttpPost]
        public async Task<IActionResult> criarConta([FromBody] CriarContaDTO dto)
        {
            try
            {
                int usuarioId = obterUsuarioLogadoId();
                var contaCriada = await _contaService.criarContaAsync(dto, usuarioId);
                return CreatedAtAction(nameof(getContaPorId), new { id = contaCriada.id }, contaCriada);
            }
            catch (Exception ex) { return BadRequest(new { mensagem = ex.Message }); }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> atualizarConta(int id, [FromBody] AtualizarContaDTO dto)
        {
            try
            {
                int usuarioId = obterUsuarioLogadoId();
                var contaAtualizada = await _contaService.atualizarContaAsync(id, dto, usuarioId);
                return Ok(contaAtualizada);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
            catch (UnauthorizedAccessException ex) { return StatusCode(403, new { mensagem = ex.Message }); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> deletarConta(int id)
        {
            try
            {
                int usuarioId = obterUsuarioLogadoId();
                await _contaService.deletarContaAsync(id, usuarioId);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
            catch (UnauthorizedAccessException ex) { return StatusCode(403, new { mensagem = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { mensagem = ex.Message }); }
        }
    }
}
