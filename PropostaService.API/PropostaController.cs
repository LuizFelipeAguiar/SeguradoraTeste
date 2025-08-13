using Microsoft.AspNetCore.Mvc;
using PropostaService.API.Models;
using PropostaService.Application.Interfaces;
using PropostaService.Domain.Entities;

namespace PropostaService.API.Controllers;

[ApiController]
[Route("api/propostas")]
public class PropostaController : ControllerBase
{
    private readonly IServicoProposta _servicoProposta;

    public PropostaController(IServicoProposta servicoProposta)
    {
        _servicoProposta = servicoProposta;
    }

    [HttpPost]
    public async Task<IActionResult> CriarProposta([FromBody] CriarPropostaRequest request)
    {
        var proposta = await _servicoProposta.CriarProposta(
            request.NomeCliente,
            request.DocumentoCliente,
            request.ValorSeguro);

        return CreatedAtAction(nameof(ObterProposta), new { id = proposta.Id }, proposta);
    }

    [HttpGet]
    public async Task<IEnumerable<Proposta>> ObterTodasPropostas()
    {
        var propostas = await _servicoProposta.ObterTodasPropostas();
        return propostas;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterProposta(Guid id)
    {
        var proposta = await _servicoProposta.ObterPropostaPorId(id);
        return proposta is null ? NotFound() : Ok(proposta);
    }


    [HttpPatch("{id}/aprovar")]
    public async Task<IActionResult> AprovarProposta(Guid id)
    {
        try
        {
            // 1. Verifica se a proposta existe
            var propostaExistente = await _servicoProposta.ObterPropostaPorId(id);
            if (propostaExistente == null)
            {
                return NotFound(new
                {
                    Sucesso = false,
                    Mensagem = $"Proposta com ID {id} não encontrada",
                    Detalhes = "Verifique o ID e tente novamente"
                });
            }

            // 2. Executa a aprovação
            await _servicoProposta.AprovarProposta(id);

            // 3. Obtém a proposta atualizada
            var propostaAtualizada = await _servicoProposta.ObterPropostaPorId(id);

            return Ok(new
            {
                Sucesso = true,
                Mensagem = "Proposta aprovada com sucesso",
                Dados = propostaAtualizada
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                Sucesso = false,
                Mensagem = "Não foi possível aprovar a proposta",
                Detalhes = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Sucesso = false,
                Mensagem = "Erro interno ao processar aprovação",
                Detalhes = ex.Message
            });
        }
    }

    [HttpPatch("{id}/rejeitar")]
    public async Task<IActionResult> RejeitarProposta(Guid id)
    {
        try
        {
            // 1. Verifica se a proposta existe
            var propostaExistente = await _servicoProposta.ObterPropostaPorId(id);
            if (propostaExistente == null)
            {
                return NotFound(new
                {
                    Sucesso = false,
                    Mensagem = $"Proposta com ID {id} não encontrada",
                    Detalhes = "Verifique o ID e tente novamente"
                });
            }

            // 2. Executa a rejeição
            await _servicoProposta.RejeitarProposta(id);

            // 3. Obtém a proposta atualizada
            var propostaAtualizada = await _servicoProposta.ObterPropostaPorId(id);

            return Ok(new
            {
                Sucesso = true,
                Mensagem = "Proposta rejeitada com sucesso",
                Dados = propostaAtualizada
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                Sucesso = false,
                Mensagem = "Não foi possível rejeitar a proposta",
                Detalhes = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Sucesso = false,
                Mensagem = "Erro interno ao processar rejeição",
                Detalhes = ex.Message
            });
        }
    }
}