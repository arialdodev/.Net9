using MediatR;
using PruebaTecnica3.Api.Dto;

namespace PruebaTecnica3.Api.Commands
{
    public class ResourceTypesCreateCommand : IRequest<bool>
    {
        public ResourceTypesCreateDto ResourceTypesCreateDto { get; private set; }

        public ResourceTypesCreateCommand(ResourceTypesCreateDto resourceTypesCreateDto)
        {
            ResourceTypesCreateDto = resourceTypesCreateDto;
        }
    }
}
