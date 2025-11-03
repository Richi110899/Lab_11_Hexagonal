using System;
using System.Threading;
using System.Threading.Tasks;
using Lab11_RicardoGomez.Application.Interfaces;
using Lab11_RicardoGomez.Domain.Entities;
using MediatR;

namespace Lab11_RicardoGomez.Application.Commands.Tickets
{
    public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, Guid>
    {
        private readonly ITicketRepository _ticketRepository;

        public CreateTicketCommandHandler(ITicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<Guid> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
        {
            var ticket = new Ticket
            {
                TicketId = Guid.NewGuid(),
                UserId = request.UserId,
                Title = request.Title,
                Description = request.Description,
                Status = request.Status,
                CreatedAt = DateTime.UtcNow
            };

            // 👇 CORREGIDO: ahora usa el nombre correcto del método
            await _ticketRepository.AddTicketAsync(ticket);

            return ticket.TicketId;
        }
    }
}