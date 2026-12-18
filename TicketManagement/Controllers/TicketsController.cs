using Microsoft.AspNetCore.Mvc;
using TicketManagement.Models;
using TicketManagement.Services;
using TicketManagement.ViewModels;

namespace TicketManagement.Controllers
{
    public class TicketsController : Controller
    {
        private readonly ITicketService obj;

        public TicketsController(ITicketService service)
        {
            obj = service;
        }

        // GET: Tickets/List
        public async Task<IActionResult> List(
            string? search,
            TicketStatus? status)
        {
            var result = await obj.GetAllAsync(status, search);

            var model = result.Select(t =>
                new TicketListViewModel
                {
                    Id = t.Id,
                    Title = t.Title,
                    Priority = t.Priority,
                    Status = t.Status,
                    CreatedDate = t.CreatedDate
                }).ToList();

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View("List", model);
        }

        // GET: Tickets/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var result = await obj.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            var model = new TicketDetailsViewModel
            {
                Id = result.Id,
                Title = result.Title,
                Description = result.Description,
                CustomerEmail = result.CustomerEmail,
                Priority = result.Priority,
                Status = result.Status,
                CreatedDate = result.CreatedDate
            };

            return View("Details", model);
        }

        // GET: Tickets/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View("Create", new CreateTicketViewModel());
        }

        // POST: Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateTicketViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", model);
            }

            var ticket = new Ticket
            {
                Title = model.Title,
                Description = model.Description,
                CustomerEmail = model.CustomerEmail,
                Priority = model.Priority
            };

            await obj.CreateAsync(ticket);

            TempData["Success"] = "Ticket created successfully.";

            return RedirectToAction("List");
        }

        // GET: Tickets/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await obj.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            var model = new TicketDetailsViewModel
            {
                Id = result.Id,
                Title = result.Title,
                Description = result.Description,
                CustomerEmail = result.CustomerEmail,
                Priority = result.Priority,
                Status = result.Status,
                CreatedDate = result.CreatedDate
            };

            return View("Delete", model);
        }

        // POST: Tickets/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool result = await obj.DeleteAsync(id);

            if (!result)
            {
                return NotFound();
            }

            TempData["Success"] = "Ticket deleted successfully.";

            return RedirectToAction("List");
        }
    }
}