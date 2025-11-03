using Lab11_RicardoGomez.Domain.Entities;
using Lab11_RicardoGomez.Application.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Lab11_RicardoGomez.Application.Queries.Tickets
{
    // Handler que ejecuta la lógica del Query
    public class GetTicketsQueryHandler : IRequestHandler<GetTicketsQuery, List<Ticket>>
    {
        private readonly ITicketRepository _ticketRepository;

        public GetTicketsQueryHandler(ITicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<List<Ticket>> Handle(GetTicketsQuery request, CancellationToken cancellationToken)
        {
            return await _ticketRepository.GetAllTicketsAsync();
        }
    }
}