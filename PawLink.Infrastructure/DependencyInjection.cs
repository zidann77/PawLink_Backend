using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PawLink.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // EF Core DbContext registration will be added here once the DbContext exists.

            return services;
        }
    }
}
