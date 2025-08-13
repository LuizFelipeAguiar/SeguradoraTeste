using System.Text.Json.Serialization;

namespace PropostaService.Domain.Entities;

public enum StatusProposta
{
    EmAnalise = 1,
    Aprovada = 2,
    Rejeitada = 3
}

public class Proposta
{
    public Guid Id { get; private set; }
    public string? NumeroProposta { get; private set; }
    public string? NomeCliente { get; private set; }
    public string? DocumentoCliente { get; private set; }
    public long? ValorSeguro { get; private set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public StatusProposta? Status { get; private set; }
    public DateTime? DataCriacao { get; private set; }
    public DateTime? DataAtualizacao { get; private set; }

    public Proposta(string nomeCliente, string documentoCliente, long? valorSeguro)
    {
        Id = Guid.NewGuid();
        NumeroProposta = GerarNumeroProposta();
        NomeCliente = nomeCliente;
        DocumentoCliente = documentoCliente;
        ValorSeguro = valorSeguro;
        Status = StatusProposta.EmAnalise;
        DataCriacao = DateTime.UtcNow;
    }

    public void Aprovar()
    {
        Status = StatusProposta.Aprovada;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Rejeitar()
    {
        Status = StatusProposta.Rejeitada;
        DataAtualizacao = DateTime.UtcNow;
    }

    private string GerarNumeroProposta()
    {
        return $"PROP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    }
}