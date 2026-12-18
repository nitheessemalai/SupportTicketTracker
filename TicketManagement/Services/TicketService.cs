using Microsoft.EntityFrameworkCore;
using TicketManagement.Data;
using TicketManagement.Models;

namespace TicketManagement.Services
{
    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext _context;

        public TicketService(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL TICKETS
        public async Task<List<Ticket>> GetAllAsync(
            TicketStatus? status = null,
            string? search = null)
        {
            var query = _context.Tickets.AsNoTracking();

            if (status.HasValue)
            {
                query = query.Where(
                    x => x.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(
                    x => x.Title.Contains(search.Trim()));
            }

            return await query
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }

        // GET TICKET BY ID
        public async Task<Ticket?> GetByIdAsync(int id)
        {
            return await _context.Tickets
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // CREATE TICKET
        public async Task<Ticket> CreateAsync(Ticket ticket)
        {
            ticket.Id = 0;
            ticket.Status = TicketStatus.Open;
            ticket.CreatedDate = DateTime.UtcNow;

            _context.Tickets.Add(ticket);

            await _context.SaveChangesAsync();

            return ticket;
        }

        // DELETE TICKET
        public async Task<bool> DeleteAsync(int id)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(x => x.Id == id);

            if (ticket == null)
                return false;

            _context.Tickets.Remove(ticket);

            await _context.SaveChangesAsync();

            return true;
        }

        // UPDATE STATUS
        public async Task<bool> UpdateStatusAsync(
            int id,
            TicketStatus status)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(x => x.Id == id);

            if (ticket == null ||
                ticket.Status == TicketStatus.Closed)
            {
                return false;
            }

            ticket.Status = status;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}