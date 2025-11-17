using Microsoft.EntityFrameworkCore;
using PruebaTecnica3.Domain.AggregateModel.ResourceAggregate;
using PruebaTecnica3.Domain.SeedWork;
using PruebaTecnica3.Infrastructure.Persistence;

namespace PruebaTecnica3.Infrastructure.Repositories
{
    public class ResourceTypesRepository : IRepository<ResourceTypes>
    {
        public readonly PruebaTecnica3DbContext _pruebaTecnica3DbContext;

        public ResourceTypesRepository(PruebaTecnica3DbContext pruebaTecnica3DbContext)
        {
            _pruebaTecnica3DbContext = pruebaTecnica3DbContext;
        }

        public async Task<bool> Create(ResourceTypes resourceTypes)
        {
            await _pruebaTecnica3DbContext.ResourceTypes.AddAsync(resourceTypes);
            await _pruebaTecnica3DbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<ResourceTypes>> GetAll(int? resourceTypeId)
        {
            if (resourceTypeId.HasValue)
            {
                return await _pruebaTecnica3DbContext.ResourceTypes
                    .Where(x => x.Id == resourceTypeId.Value)
                    .ToListAsync();
            }

            return await _pruebaTecnica3DbContext.ResourceTypes.ToListAsync();
        }




    }
}
