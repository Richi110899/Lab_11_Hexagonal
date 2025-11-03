using System;
using System.Threading;
using System.Threading.Tasks;
using Lab11_RicardoGomez.Application.Interfaces;
using Lab11_RicardoGomez.Domain.Entities;
using MediatR;

namespace Lab11_RicardoGomez.Application.Commands.Users
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;

        public CreateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Username = request.Username,
                PasswordHash = request.PasswordHash,
                Email = request.Email,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddUserAsync(user);
            return user.UserId;
        }
    }
}