using System.ComponentModel.DataAnnotations;
using TicketManagement.Models;

namespace TicketManagement.ViewModels
{
    public class CreateTicketViewModel
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string CustomerEmail { get; set; } = string.Empty;

        public TicketPriority Priority { get; set; }
            = TicketPriority.Medium;
    }
}