using MediatR;
using PruebaTecnica3.Domain.AggregateModel.ResourceAggregate;

namespace PruebaTecnica3.Api.Queries
{
    public class ResourceTypesGetAllListQuery : IRequest<List<ResourceTypes>>
    {
        public int? ResourceTypesId { get; private set; }

        public ResourceTypesGetAllListQuery(int? resourceTypesId)
        {
            ResourceTypesId = resourceTypesId;
        }
    }
}
