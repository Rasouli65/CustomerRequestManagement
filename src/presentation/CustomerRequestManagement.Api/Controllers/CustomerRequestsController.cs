using CustomerRequestManagement.Application.CustomerRequests.Commands.CreateCustomerRequest;
using CustomerRequestManagement.Application.CustomerRequests.Commands.UpdateCustomerRequestStatus;
using CustomerRequestManagement.Application.CustomerRequests.Queries.GetCustomerRequests;
using CustomerRequestManagement.Application.CustomerRequests.Queries.SearchCustomerRequest;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CustomerRequestManagement.Api.Controllers
{
    [ApiController]
    [Route("api/customer-requests")]
    public class CustomerRequestsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerRequestsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost]
        public async Task<IActionResult> Create(
            CreateCustomerRequestCommand command)
        {
            var id = await _mediator.Send(command);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                id);
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(
                new GetCustomerRequestsQuery());

            return Ok(result);
        }


        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] SearchCustomerRequestsQuery query)
        {
            var result = await _mediator.Send(query);

            return Ok(result);
        }


        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            Guid id,
            UpdateCustomerRequestStatusCommand command)
        {
            if (id != command.RequestId)
                return BadRequest();

            await _mediator.Send(command);

            return NoContent();
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(
                new GetCustomerRequestByIdQuery(id));

            if (result is null)
                return NotFound();

            return Ok(result);
        }
    }
}
