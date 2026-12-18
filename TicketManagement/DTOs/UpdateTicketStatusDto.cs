using System.ComponentModel.DataAnnotations;
using TicketManagement.Models;

namespace TicketManagement.DTOs
{
    public class UpdateTicketStatusDto
    {
        [Required]
        [EnumDataType(typeof(TicketStatus))]
        public TicketStatus Status { get; set; }
    }
}