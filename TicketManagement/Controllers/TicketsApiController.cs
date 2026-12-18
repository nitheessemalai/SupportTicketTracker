using Microsoft.AspNetCore.Mvc;
using TicketManagement.DTOs;
using TicketManagement.Models;
using TicketManagement.Services;

namespace TicketManagement.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    public class TicketsApiController : ControllerBase
    {
        private readonly ITicketService obj;

        public TicketsApiController(ITicketService service)
        {
            obj = service;
        }

        // GET: api/tickets
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] TicketStatus? status)
        {
            var result = await obj.GetAllAsync(status, search);

            return Ok(result);
        }

        // GET: api/tickets/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await obj.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Ticket not found"
                });
            }

            return Ok(result);
        }

        // POST: api/tickets
        [HttpPost]
        public async Task<IActionResult> Create(
            CreateTicketDto model)
        {
            var ticket = new Ticket
            {
                Title = model.Title,
                Description = model.Description,
                CustomerEmail = model.CustomerEmail,
                Priority = model.Priority
            };

            var result = await obj.CreateAsync(ticket);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result);
        }

        // PATCH: api/tickets/5/status
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            UpdateTicketStatusDto model)
        {
            bool result = await obj.UpdateStatusAsync(
                id, model.Status);

            if (!result)
            {
                var ticket = await obj.GetByIdAsync(id);

                if (ticket == null)
                {
                    return NotFound(new
                    {
                        message = "Ticket not found"
                    });
                }

                return Conflict(new
                {
                    message = "Closed tickets cannot be modified"
                });
            }

            return Ok(new
            {
                message = "Ticket status updated successfully"
            });
        }

        // DELETE: api/tickets/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool result = await obj.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Ticket not found"
                });
            }

            return Ok(new
            {
                message = "Ticket deleted successfully"
            });
        }
    }
}