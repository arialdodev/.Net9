
using PruebaTecnica3.Domain.SeedWork;

namespace PruebaTecnica3.Domain.AggregateModel.ResourceAggregate
{
    public class Resource : Entity, IAggregateRoot
    {
        public string Name { get; set; }

        public Resource(string name, int resourceTypesId)
        {
            Name = name;
            ResourceTypesId = resourceTypesId;
        }

        public int ResourceTypesId { get; private set; }
        public ICollection<ResourceTypes> ResourceTypes { get; private set; } = null!;
    }
}
