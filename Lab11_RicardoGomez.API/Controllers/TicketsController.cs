using Lab11_RicardoGomez.Application.Commands.Tickets;
using Lab11_RicardoGomez.Application.Queries.Tickets;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Lab11_RicardoGomez.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TicketsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {
            var result = await _mediator.Send(new GetTicketsQuery());
            return Ok(result);
        }
    }
}