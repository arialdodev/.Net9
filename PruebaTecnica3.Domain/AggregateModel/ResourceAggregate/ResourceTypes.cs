using PruebaTecnica3.Domain.SeedWork;

namespace PruebaTecnica3.Domain.AggregateModel.ResourceAggregate
{
    public class ResourceTypes : Entity
    {
        public string TypeName { get; private set; }
        public string Description { get; private set; }
        public ResourceTypes() { }

        public ResourceTypes(string typeName, string description)
        {
            TypeName = typeName;
            Description = description;
        }

        public ICollection<Resource> Resources { get; private set; } = [];
    }
}
