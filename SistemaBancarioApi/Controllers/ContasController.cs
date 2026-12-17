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

        private int obterUsuarioLogadoId() =>
            int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpGet]
        public async Task<IActionResult> getMinhasContas()
        {
            var contas = await _contaService.listarContasDoUsuarioAsync(obterUsuarioLogadoId());
            return Ok(contas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getContaPorId(int id)
        {
            try
            {
                var conta = await _contaService.obterContaPorIdAsync(id, obterUsuarioLogadoId());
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
                var contaCriada = await _contaService.criarContaAsync(dto, obterUsuarioLogadoId());
                return CreatedAtAction(nameof(getContaPorId), new { id = contaCriada.id }, contaCriada);
            }
            catch (InvalidOperationException ex) { return BadRequest(new { mensagem = ex.Message }); }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> atualizarConta(int id, [FromBody] AtualizarContaDTO dto)
        {
            try
            {
                var contaAtualizada = await _contaService.atualizarContaAsync(id, dto, obterUsuarioLogadoId());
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
                await _contaService.deletarContaAsync(id, obterUsuarioLogadoId());
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
            catch (UnauthorizedAccessException ex) { return StatusCode(403, new { mensagem = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { mensagem = ex.Message }); }
        }
    }
}
