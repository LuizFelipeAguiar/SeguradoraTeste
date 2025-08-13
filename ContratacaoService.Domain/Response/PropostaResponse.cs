using ContratacaoService.Domain;
using System.Text.Json.Serialization;

namespace ContratacaoService.Infrastructure.Services;

public class PropostaResponse
{
    public Guid Id { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public StatusProposta Status { get; set; }

    // Outras propriedades necessárias
}