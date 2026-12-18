using TicketManagement.Models;

namespace TicketManagement.ViewModels
{
    public class TicketListViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public TicketPriority Priority { get; set; }

        public TicketStatus Status { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}