using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PruebaTecnica3.Domain.AggregateModel.ResourceAggregate;
using PruebaTecnica3.Domain.SeedWork;
using PruebaTecnica3.Infrastructure.Persistence;
using PruebaTecnica3.Infrastructure.Repositories;

namespace PruebaTecnica3.Infrastructure
{
    public static class InjectionDbContext
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<PruebaTecnica3DbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DbConnection")));

            services.AddScoped<IRepository<ResourceTypes>, ResourceTypesRepository>();

            return services;
        }
    }
}
