using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;
using Microsoft.AspNetCore.Mvc;
namespace HelpDesk.Mvc.Controllers;
public class HomeController(ITicketService tickets) : Controller
{
    public async Task<IActionResult> Index() { var all = await tickets.GetAllAsync(); return View(new DashboardViewModel { TotalTickets = all.Count, OpenTickets = all.Count(x => x.Status == "Open"), ClosedTickets = all.Count(x => x.Status == "Closed") }); }
}
