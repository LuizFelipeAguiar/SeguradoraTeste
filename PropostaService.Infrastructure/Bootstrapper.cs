

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PropostaService.Domain.Interfaces;
using PropostaService.Infrastructure.Data;
using PropostaService.Infrastructure.Repository;

namespace PropostaService.Infrastructure;

public static class Bootstrapper
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configurationManager)
    {
        AddContext(services, configurationManager);
        AddUnitToWork(services);
        AddRepositories(services);
    }

    private static void AddContext(IServiceCollection service, IConfiguration configurationManager)
    {
        _ = bool.TryParse(configurationManager.GetSection("Configuration:DatabaseInMemory").Value, out bool bancoDeDadosInMemory);

        if (!bancoDeDadosInMemory)
        {
            var connectionString = configurationManager.GetConnectionString("Connection");

            service.AddDbContext<PropostaDbContext>(dbContextOptions =>
            {
                dbContextOptions.UseOracle(connectionString);
            });
        }
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IPropostaRepository, PropostaRepository>();

    }

    private static void AddUnitToWork(IServiceCollection services)
    {
        services.AddScoped<IUnitToWork, UnitToWork>();
    }
}
