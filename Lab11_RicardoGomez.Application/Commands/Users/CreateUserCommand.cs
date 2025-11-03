using System;
using MediatR;

namespace Lab11_RicardoGomez.Application.Commands.Users
{
    public class CreateUserCommand : IRequest<Guid>
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? Email { get; set; }
    }
}