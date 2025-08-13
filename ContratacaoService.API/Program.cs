using ContratacaoService.Application.Interface.Services;
using ContratacaoService.Application.Services;
using ContratacaoService.Infrastructure;
using ContratacaoService.Infrastructure.Services;
using Microsoft.OpenApi.Models;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

// Configurações RabbitMQ do appsettings.json
var rabbitConfigSection = builder.Configuration.GetSection("RabbitMQ");
var rabbitConfig = new RabbitMqConfig
{
    HostName = rabbitConfigSection["HostName"] ?? "localhost",
    QueueName = rabbitConfigSection["QueueName"] ?? "propostas_aprovadas",
    Port = int.Parse(rabbitConfigSection["Port"] ?? "5672"),
    UserName = rabbitConfigSection["UserName"] ?? "guest",
    Password = rabbitConfigSection["Password"] ?? "guest"
};
builder.Services.AddSingleton(rabbitConfig);

// ConnectionFactory opcional
builder.Services.AddSingleton(sp => new ConnectionFactory
{
    HostName = rabbitConfig.HostName,
    Port = rabbitConfig.Port,
    UserName = rabbitConfig.UserName,
    Password = rabbitConfig.Password
});

// Infraestrutura e serviços
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IContratacaoService, ContratacaoServico>();

// HostedService
builder.Services.AddHostedService<PropostaAprovadaConsumer>();

// Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ContratacaoService API",
        Version = "v1",
        Description = "API para gerenciamento de contratações"
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ContratacaoService API v1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
