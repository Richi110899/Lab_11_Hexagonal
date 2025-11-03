using Lab11_RicardoGomez.Domain.Entities;
using MediatR;
using System.Collections.Generic;

namespace Lab11_RicardoGomez.Application.Queries.Tickets
{
    // Este es el "request" que se enviará al Mediator
    public record GetTicketsQuery() : IRequest<List<Ticket>>;
}