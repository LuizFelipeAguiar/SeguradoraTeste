using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PropostaService.Application.Interfaces;
using PropostaService.Application.Services;
using PropostaService.Domain.Interfaces;
using PropostaService.Infrastructure;
using PropostaService.Infrastructure.Data;
using PropostaService.Infrastructure.Messaging;
using PropostaService.Infrastructure.Repository;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

// --- Configuração do Oracle via appsettings ou environment ---
var oracleConnection = Environment.GetEnvironmentVariable("Connection")
                        ?? builder.Configuration.GetConnectionString("Connection");

builder.Services.AddDbContext<PropostaDbContext>(options =>
    options.UseOracle(oracleConnection));

// --- Configuração RabbitMQ via DI ---
// 1. Primeiro registre o IConnectionFactory
builder.Services.AddSingleton<IConnectionFactory>(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    return new ConnectionFactory()
    {
        HostName = configuration["RabbitMQ:HostName"] ?? "rabbitmq",
        Port = GetConfigValue(configuration, "RabbitMQ:Port", 5672),
        UserName = configuration["RabbitMQ:UserName"] ?? "guest",
        Password = configuration["RabbitMQ:Password"] ?? "guest",
        DispatchConsumersAsync = true,
        AutomaticRecoveryEnabled = true,
        NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
    };
});

// 2. Depois registre o IRabbitMqConnection que depende do IConnectionFactory
builder.Services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();

// --- Serviços e repositórios ---
builder.Services.AddScoped<IServicoProposta, ServicoProposta>();
builder.Services.AddScoped<IPropostaRepository, PropostaRepository>();
builder.Services.AddInfrastructure(builder.Configuration);

// --- Controllers e Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "PropostaService API",
        Version = "v1",
        Description = "API para gerenciamento de propostas"
    });
});

var app = builder.Build();

// --- Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PropostaService API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Método auxiliar para obter valores de configuração
static int GetConfigValue(IConfiguration configuration, string key, int defaultValue)
{
    var value = configuration[key];
    if (int.TryParse(value, out int result))
    {
        return result;
    }
    return defaultValue;
}