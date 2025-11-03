using System;
using MediatR;

namespace Lab11_RicardoGomez.Application.Commands.Tickets
{
    // Command para crear un nuevo ticket
    public class CreateTicketCommand : IRequest<Guid>
    {
        public Guid UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Pending";
    }
}