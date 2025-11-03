using Lab11_RicardoGomez.Domain.Entities;

namespace Lab11_RicardoGomez.Domain.Interfaces
{
    public interface ITicketRepository
    {
        Task AddAsync(Ticket ticket);
        Task<Ticket?> GetByIdAsync(Guid id);
        Task<IEnumerable<Ticket>> GetAllAsync();
    }
}