using System.ComponentModel.DataAnnotations;

namespace ContratacaoService.API.DTOs;

public class ContratarPropostaRequest
{
    [Required]
    public Guid PropostaId { get; set; }
}