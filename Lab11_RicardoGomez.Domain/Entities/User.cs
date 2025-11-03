using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab11_RicardoGomez.Domain.Entities
{
    [Table("users")]
    public class User
    {
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("username")]
        public string Username { get; set; } = string.Empty;

        [Column("password_hash")]
        public string PasswordHash { get; set; } = string.Empty;

        [Column("email")]
        public string? Email { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relaciones
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}