using SportRadar.API.Filters;
using SportRadar.Application.Interfaces;
using SportRadar.Application.Services;

namespace SportRadar.API.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddSportradarDependencies(this IServiceCollection services)
        {
            //  Application Services
            services.AddSingleton(typeof(IGenericRepository<>), typeof(InMemoryRepository<>));
            services.AddSingleton<IBetProcessorService, BetProcessorService>();

            //  Filters
            services.AddScoped<ValidateModelAttribute>();

            //  Controllers
            services.AddControllers();

            //  Swagger
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }
    }
}
