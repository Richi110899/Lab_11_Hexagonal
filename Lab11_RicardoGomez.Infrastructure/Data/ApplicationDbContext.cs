using Lab11_RicardoGomez.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lab11_RicardoGomez.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
            
        // 🔹 Tablas del dominio
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Ticket> Tickets { get; set; } = null!;
        public DbSet<Response> Responses { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<UserRole> UserRoles { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ================================================
            // 🧩 CONFIGURACIÓN DE USERS
            // ================================================
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");

                entity.HasKey(u => u.UserId);

                entity.Property(u => u.UserId)
                      .HasColumnName("user_id")
                      .IsRequired();

                entity.Property(u => u.Username)
                      .HasColumnName("username")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(u => u.PasswordHash)
                      .HasColumnName("password_hash")
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(u => u.Email)
                      .HasColumnName("email")
                      .HasMaxLength(150);

                entity.Property(u => u.CreatedAt)
                      .HasColumnName("created_at")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Relación uno a muchos con Tickets
                entity.HasMany(u => u.Tickets)
                      .WithOne(t => t.User)
                      .HasForeignKey(t => t.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Relación muchos a muchos con Roles (UserRoles)
                entity.HasMany(u => u.UserRoles)
                      .WithOne(ur => ur.User)
                      .HasForeignKey(ur => ur.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ================================================
            // 🧾 CONFIGURACIÓN DE TICKETS
            // ================================================
            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.ToTable("tickets");

                entity.HasKey(t => t.TicketId);

                entity.Property(t => t.TicketId)
                      .HasColumnName("ticket_id")
                      .IsRequired();

                entity.Property(t => t.UserId)
                      .HasColumnName("user_id")
                      .IsRequired();

                entity.Property(t => t.Title)
                      .HasColumnName("title")
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(t => t.Description)
                      .HasColumnName("description");

                entity.Property(t => t.Status)
                      .HasColumnName("status")
                      .HasMaxLength(20)
                      .IsRequired();

                entity.Property(t => t.CreatedAt)
                      .HasColumnName("created_at")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(t => t.ClosedAt)
                      .HasColumnName("closed_at");

                entity.HasOne(t => t.User)
                      .WithMany(u => u.Tickets)
                      .HasForeignKey(t => t.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ================================================
            // 🧠 CONFIGURACIÓN DE ROLES
            // ================================================
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("roles");

                entity.HasKey(r => r.RoleId);

                entity.Property(r => r.RoleId)
                      .HasColumnName("role_id")
                      .IsRequired();

                entity.Property(r => r.RoleName)
                      .HasColumnName("role_name")
                      .HasMaxLength(50)
                      .IsRequired();
            });

            // ================================================
            // 🔗 CONFIGURACIÓN DE USER_ROLES (pivote)
            // ================================================
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("user_roles");

                entity.HasKey(ur => new { ur.UserId, ur.RoleId });

                entity.Property(ur => ur.UserId)
                      .HasColumnName("user_id")
                      .IsRequired();

                entity.Property(ur => ur.RoleId)
                      .HasColumnName("role_id")
                      .IsRequired();

                entity.Property(ur => ur.AssignedAt)
                      .HasColumnName("assigned_at")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Relaciones
                entity.HasOne(ur => ur.User)
                      .WithMany(u => u.UserRoles)
                      .HasForeignKey(ur => ur.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ur => ur.Role)
                      .WithMany()
                      .HasForeignKey(ur => ur.RoleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ================================================
            // 💬 CONFIGURACIÓN DE RESPONSES
            // ================================================
            modelBuilder.Entity<Response>(entity =>
            {
                entity.ToTable("responses");

                entity.HasKey(r => r.ResponseId);

                entity.Property(r => r.ResponseId)
                      .HasColumnName("response_id")
                      .IsRequired();

                entity.Property(r => r.TicketId)
                      .HasColumnName("ticket_id")
                      .IsRequired();

                entity.Property(r => r.ResponderId)
                      .HasColumnName("responder_id")
                      .IsRequired();

                entity.Property(r => r.Message)
                      .HasColumnName("message")
                      .IsRequired();

                entity.Property(r => r.CreatedAt)
                      .HasColumnName("created_at")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Relaciones
                entity.HasOne(r => r.Ticket)
                      .WithMany()
                      .HasForeignKey(r => r.TicketId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey(r => r.ResponderId);
            });
        }
    }
}
