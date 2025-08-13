using ContratacaoService.API.DTOs;
using ContratacaoService.Application.Interface.Services;
using ContratacaoService.Domain;
using Microsoft.AspNetCore.Mvc;

namespace ContratacaoService.API.Controllers;

[ApiController]
[Route("api/contratacoes")]
public class ContratacaoController : ControllerBase
{
    private readonly IContratacaoService _service;

    public ContratacaoController(IContratacaoService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> ContratarProposta([FromBody] ContratarPropostaRequest request)
    {
        try
        {
            var contratacao = await _service.ContratarProposta(request.PropostaId);
            return CreatedAtAction(nameof(ObterContratacao),
                new { id = contratacao.Id }, contratacao);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Mensagem = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IEnumerable<Contratacao>> ObterTdoasContratacoes()
    {
        var propostas = await _service.ListarContratacoes();
        return propostas;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterContratacao(Guid id)
    {
        var contratacao = await _service.ObterContratacao(id);
        return contratacao != null ? Ok(contratacao) : NotFound();
    }

    // Outros endpoints...
}