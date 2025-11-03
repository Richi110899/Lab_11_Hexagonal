using System;

namespace Lab11_RicardoGomez.Domain.Entities
{
    public class Response
    {
        public Guid ResponseId { get; set; }
        public Guid TicketId { get; set; }
        public Guid ResponderId { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public object Ticket { get; }
    }
}