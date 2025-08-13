using System.Text.Json.Serialization;

namespace ContratacaoService.Domain;
public enum StatusProposta
{
    EmAnalise = 1,
    Aprovada = 2,
    Rejeitada = 3
}
public class Contratacao
{

    public Guid Id { get; private set; }
    public Guid PropostaId { get; private set; }
    public DateTime DataContratacao { get; private set; }
    public string NumeroContrato { get; private set; }

    public Contratacao(Guid propostaId)
    {
        Id = Guid.NewGuid();
        PropostaId = propostaId;
        DataContratacao = DateTime.UtcNow;
        NumeroContrato = GerarNumeroContrato();
    }

    private string GerarNumeroContrato()
    {
        return $"CONT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    }
}