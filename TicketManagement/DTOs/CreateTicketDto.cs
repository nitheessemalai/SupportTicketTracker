using System.ComponentModel.DataAnnotations;
using TicketManagement.Models;

namespace TicketManagement.DTOs
{
    public class CreateTicketDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [EnumDataType(typeof(TicketPriority))]
        public TicketPriority Priority { get; set; }
    }
}