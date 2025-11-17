using Microsoft.EntityFrameworkCore;
using PruebaTecnica3.Domain.AggregateModel.ResourceAggregate;

namespace PruebaTecnica3.Infrastructure.Persistence
{
    public class PruebaTecnica3DbContext : DbContext
    {
        public PruebaTecnica3DbContext(DbContextOptions<PruebaTecnica3DbContext> options)
    : base(options)
        {
        }

        public DbSet<Resource> Resource => Set<Resource>();
        public DbSet<ResourceTypes> ResourceTypes => Set<ResourceTypes>();

    }
}
