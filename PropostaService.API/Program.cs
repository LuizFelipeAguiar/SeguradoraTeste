using Microsoft.EntityFrameworkCore;
using PropostaService.Application.Interfaces;
using PropostaService.Application.Services;
using PropostaService.Domain.Interfaces;
using PropostaService.Infrastructure;
using PropostaService.Infrastructure.Data;
using PropostaService.Infrastructure.Messaging;
using PropostaService.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

// --- Configuração do Oracle via appsettings ou environment ---
var oracleConnection = Environment.GetEnvironmentVariable("Connection")
                        ?? builder.Configuration.GetConnectionString("Connection");

builder.Services.AddDbContext<PropostaDbContext>(options =>
    options.UseOracle(oracleConnection));

// --- Configuração RabbitMQ via DI ---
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
