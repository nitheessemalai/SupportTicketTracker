using TicketManagement.Models;

namespace TicketManagement.ViewModels
{
    public class TicketDetailsViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string CustomerEmail { get; set; } = string.Empty;

        public TicketPriority Priority { get; set; }

        public TicketStatus Status { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}