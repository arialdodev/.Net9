using MediatR;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica3.Api.Commands;
using PruebaTecnica3.Api.Dto;
using PruebaTecnica3.Api.Queries;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PruebaTecnica3.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceTypesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ResourceTypesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ResourceTypesCreateDto resourceTypesCreateDto)
        {
            var command = new ResourceTypesCreateCommand(resourceTypesCreateDto);
            var result = await _mediator.Send(command);
            return StatusCode(200, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int? resourceTypesId)
        {
            var query = new ResourceTypesGetAllListQuery(resourceTypesId);
            var result = await _mediator.Send(query);
            return StatusCode(200, result);

        }
    }
}
