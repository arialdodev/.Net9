using MediatR;
using PruebaTecnica3.Domain.AggregateModel.ResourceAggregate;
using PruebaTecnica3.Domain.SeedWork;

namespace PruebaTecnica3.Api.Queries
{
    public class ResourceTypesGetAllListQueryHandler : IRequestHandler<ResourceTypesGetAllListQuery, List<ResourceTypes>>
    {
        public IRepository<ResourceTypes> _repositoryTypes;

        public ResourceTypesGetAllListQueryHandler(IRepository<ResourceTypes> resourceTypes)
        {
            _repositoryTypes = resourceTypes;
        }


        public Task<List<ResourceTypes>> Handle(ResourceTypesGetAllListQuery request, CancellationToken cancellationToken)
        {
            var resourcesList = _repositoryTypes.GetAll(request.ResourceTypesId);
            return resourcesList;
        }
    }
}
