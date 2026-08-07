using HelpDesk.Api.Controllers;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HelpDesk.Tests.Controllers;

public class TicketControllerTests
{
    private static Ticket Sample(int id = 1) => new() { Id = id, Title = "VPN unavailable", Description = "Cannot connect to VPN", Priority = "High", Status = "Open", RaisedBy = "Sujal", CreatedDate = DateTime.UtcNow };
    [Fact]
    public async Task GetAllTickets_ReturnsOkResult_WhenTicketsExist()
    {
        var repo = new Mock<ITicketRepository>(); repo.Setup(x => x.GetAllTicketsAsync()).ReturnsAsync([Sample()]);
        var result = await new TicketController(repo.Object).GetAllTickets();
        var ok = Assert.IsType<OkObjectResult>(result.Result); Assert.Single(Assert.IsType<List<Ticket>>(ok.Value));
    }
    [Fact]
    public async Task GetTicketById_ReturnsOkResult_WhenTicketExists()
    {
        var repo = new Mock<ITicketRepository>(); repo.Setup(x => x.GetTicketByIdAsync(1)).ReturnsAsync(Sample());
        var result = await new TicketController(repo.Object).GetTicketById(1);
        Assert.IsType<OkObjectResult>(result.Result);
    }
    [Fact]
    public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        var repo = new Mock<ITicketRepository>(); repo.Setup(x => x.GetTicketByIdAsync(99)).ReturnsAsync((Ticket?)null);
        var result = await new TicketController(repo.Object).GetTicketById(99);
        Assert.IsType<NotFoundResult>(result.Result);
    }
    [Fact]
    public async Task CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully()
    {
        var repo = new Mock<ITicketRepository>(); repo.Setup(x => x.CreateTicketAsync(It.IsAny<Ticket>())).ReturnsAsync(1);
        var result = await new TicketController(repo.Object).CreateTicket(Sample());
        Assert.IsType<CreatedAtActionResult>(result.Result); repo.Verify(x => x.CreateTicketAsync(It.IsAny<Ticket>()), Times.Once);
    }
    [Fact]
    public async Task CreateTicket_ReturnsBadRequest_WhenTicketIsNull()
    {
        var result = await new TicketController(new Mock<ITicketRepository>().Object).CreateTicket(null);
        Assert.IsType<BadRequestResult>(result.Result);
    }
    [Fact]
    public async Task GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist()
    {
        var repo = new Mock<ITicketRepository>(); repo.Setup(x => x.GetTicketsByStatusAsync("Open")).ReturnsAsync([Sample()]);
        var result = await new TicketController(repo.Object).GetTicketsByStatus("Open");
        var ok = Assert.IsType<OkObjectResult>(result.Result); Assert.Single(Assert.IsType<List<Ticket>>(ok.Value));
    }
}
