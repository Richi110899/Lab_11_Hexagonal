using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Lab11_RicardoGomez.Domain.Entities;

namespace Lab11_RicardoGomez.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User> AddUserAsync(User user);
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(Guid id);
    }
}