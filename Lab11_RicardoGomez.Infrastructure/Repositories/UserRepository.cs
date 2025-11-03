using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Lab11_RicardoGomez.Application.Interfaces;
using Lab11_RicardoGomez.Domain.Entities;
using Lab11_RicardoGomez.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Lab11_RicardoGomez.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> AddUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
        }
    }
}