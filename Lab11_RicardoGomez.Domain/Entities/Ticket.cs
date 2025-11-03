using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab11_RicardoGomez.Domain.Entities
{
    [Table("tickets")] // Nombre de la tabla
    public class Ticket
    {
        [Column("ticket_id")]
        public Guid TicketId { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("description")]
        public string Description { get; set; } = string.Empty;

        [Column("status")]
        public string Status { get; set; } = "abierto";

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("closed_at")]
        public DateTime? ClosedAt { get; set; }

        public User? User { get; }
    }
}