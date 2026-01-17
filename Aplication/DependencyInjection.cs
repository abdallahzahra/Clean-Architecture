using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Aplication
{
   public static class DependencyInjection
    {
        public static IServiceCollection AddAplication(this IServiceCollection services)
        {
            // Register application services here
            var assembly = typeof(DependencyInjection).Assembly;
            services.AddMediatR(configuration=> 
            configuration.RegisterServicesFromAssembly(assembly));
            services.AddValidatorsFromAssembly(assembly);
            return services;
        }
    }
}
