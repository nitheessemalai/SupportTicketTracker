using TicketManagement.Models;

namespace TicketManagement.Services
{
    public interface ITicketService
    {
        Task<List<Ticket>> GetAllAsync(
            TicketStatus? status = null,
            string? search = null);

        Task<Ticket?> GetByIdAsync(int id);

        Task<Ticket> CreateAsync(Ticket ticket);

        Task<bool> DeleteAsync(int id);

        Task<bool> UpdateStatusAsync(
            int id,
            TicketStatus status);
    }
}