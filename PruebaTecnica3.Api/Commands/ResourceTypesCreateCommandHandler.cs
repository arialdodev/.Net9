using MediatR;
using PruebaTecnica3.Domain.AggregateModel.ResourceAggregate;
using PruebaTecnica3.Domain.SeedWork;

namespace PruebaTecnica3.Api.Commands
{
    public class ResourceTypesCreateCommandHandler : IRequestHandler<ResourceTypesCreateCommand, bool>
    {
        public readonly IRepository<ResourceTypes> _resourceTypes;
        public readonly ILogger<ResourceTypesCreateCommandHandler> _logger;


        public ResourceTypesCreateCommandHandler(
            IRepository<ResourceTypes> resourceTypes,
            ILogger<ResourceTypesCreateCommandHandler> logger
            )
        {
            _resourceTypes = resourceTypes;
            _logger = logger;
        }

        public async Task<bool> Handle(ResourceTypesCreateCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("📝 Recibido comando para crear ResourceType: {TypeName}", request.ResourceTypesCreateDto.TypeName);

            var entity = new ResourceTypes(request.ResourceTypesCreateDto.TypeName, request.ResourceTypesCreateDto.Description);

            _logger.LogError("aqui murio");
            return await _resourceTypes.Create(entity);
        }
    }
}
