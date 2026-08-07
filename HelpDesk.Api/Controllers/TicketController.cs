using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketController(ITicketRepository repository) : ControllerBase
{
    [HttpGet("All")] public async Task<ActionResult<List<Ticket>>> GetAllTickets() => Ok(await repository.GetAllTicketsAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<Ticket>> GetTicketById(int id) => (await repository.GetTicketByIdAsync(id)) is { } ticket ? Ok(ticket) : NotFound();
    [HttpPost] public async Task<ActionResult<Ticket>> CreateTicket(Ticket? ticket)
    {
        if (ticket is null) return BadRequest();
        ticket.Id = 0; ticket.Status = "Open"; ticket.CreatedDate = DateTime.UtcNow;
        await repository.CreateTicketAsync(ticket); return CreatedAtAction(nameof(GetTicketById), new { id = ticket.Id }, ticket);
    }
    [HttpPut("{id:int}")] public async Task<IActionResult> UpdateTicket(int id, Ticket? ticket)
    {
        if (ticket is null || id != ticket.Id) return BadRequest();
        if (await repository.GetTicketByIdAsync(id) is null) return NotFound();
        await repository.UpdateTicketAsync(ticket); return Ok(ticket);
    }
    [HttpDelete("{id:int}")] public async Task<IActionResult> DeleteTicket(int id)
    {
        if (await repository.GetTicketByIdAsync(id) is null) return NotFound();
        await repository.DeleteTicketAsync(id); return Ok();
    }
    [HttpGet("Status/{status}")] public async Task<ActionResult<List<Ticket>>> GetTicketsByStatus(string status) => Ok(await repository.GetTicketsByStatusAsync(status));
}
