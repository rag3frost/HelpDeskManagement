using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace HelpDesk.Mvc.Controllers;
public class TicketsController(ITicketService service) : Controller
{
    public async Task<IActionResult> Index(string? status) { ViewBag.Statuses = Statuses(status); return View(string.IsNullOrWhiteSpace(status) ? await service.GetAllAsync() : await service.GetByStatusAsync(status)); }
    public async Task<IActionResult> Details(int id) => (await service.GetByIdAsync(id)) is { } ticket ? View(ticket) : NotFound();
    public IActionResult Create() { SetOptions(); return View(new Ticket()); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Ticket ticket) { ticket.Status = "Open"; if (!ModelState.IsValid) { SetOptions(); return View(ticket); } return await service.CreateAsync(ticket) is null ? Problem("The API could not create the ticket.") : RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var ticket = await service.GetByIdAsync(id); if (ticket is null) return NotFound(); SetOptions(ticket); return View(ticket); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(Ticket ticket) { if (!ModelState.IsValid) { SetOptions(ticket); return View(ticket); } return await service.UpdateAsync(ticket) ? RedirectToAction(nameof(Index)) : NotFound(); }
    public async Task<IActionResult> Delete(int id) => (await service.GetByIdAsync(id)) is { } ticket ? View(ticket) : NotFound();
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id) => await service.DeleteAsync(id) ? RedirectToAction(nameof(Index)) : NotFound();
    private static IEnumerable<SelectListItem> Statuses(string? selected = null) => new[] { "Open", "In Progress", "Closed" }.Select(x => new SelectListItem(x, x, x == selected));
    private void SetOptions(Ticket? ticket = null) { ViewBag.Priorities = new SelectList(new[] { "Low", "Medium", "High" }, ticket?.Priority); ViewBag.Statuses = Statuses(ticket?.Status); }
}
