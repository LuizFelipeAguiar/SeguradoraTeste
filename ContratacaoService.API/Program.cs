using ContratacaoService.Application.Interface.Services;
using ContratacaoService.Application.Services;
using ContratacaoService.Infrastructure;
using ContratacaoService.Infrastructure.Services;
using Microsoft.OpenApi.Models;
using RabbitMQ.Client;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configurações RabbitMQ do appsettings.json usando IOptions
builder.Services.Configure<RabbitMqConfig>(builder.Configuration.GetSection("RabbitMQ"));

// Registrar RabbitMqConfig como singleton para injeção direta
builder.Services.AddSingleton(sp =>
{
    var config = new RabbitMqConfig();
    builder.Configuration.GetSection("RabbitMQ").Bind(config);
    return config;
});

// ConnectionFactory
builder.Services.AddSingleton<IConnectionFactory>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    return new ConnectionFactory
    {
        HostName = configuration["RabbitMQ:HostName"] ?? "rabbitmq",
        Port = GetConfigValue(configuration, "RabbitMQ:Port", 5672),
        UserName = configuration["RabbitMQ:UserName"] ?? "guest",
        Password = configuration["RabbitMQ:Password"] ?? "guest",
        AutomaticRecoveryEnabled = true,
        NetworkRecoveryInterval = TimeSpan.FromSeconds(10),
        DispatchConsumersAsync = true
    };
});

// Infraestrutura e serviços
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IContratacaoService, ContratacaoServico>();

// HostedService - Consumer RabbitMQ
builder.Services.AddHostedService<PropostaAprovadaConsumer>();

// Swagger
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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ContratacaoService API v1");
        c.RoutePrefix = "swagger";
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