using Lab11_RicardoGomez.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lab11_RicardoGomez.Application.Interfaces
{
    public interface ITicketRepository
    {
        Task<List<Ticket>> GetAllTicketsAsync();
        Task<Ticket> AddTicketAsync(Ticket ticket);
    }
}