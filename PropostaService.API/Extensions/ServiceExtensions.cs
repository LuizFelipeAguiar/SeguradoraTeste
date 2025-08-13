using PropostaService.Application.Interfaces;
using PropostaService.Application.Services;
using PropostaService.Domain.Interfaces;
using PropostaService.Infrastructure.Repository;


namespace PropostaService.API.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IServicoProposta, ServicoProposta>();
            services.AddScoped<IPropostaRepository, PropostaRepository>();

            return services;
        }
    }
}