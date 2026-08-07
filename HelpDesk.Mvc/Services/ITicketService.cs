using HelpDesk.Mvc.Models;
namespace HelpDesk.Mvc.Services;
public interface ITicketService
{
    Task<List<Ticket>> GetAllAsync(); Task<Ticket?> GetByIdAsync(int id); Task<Ticket?> CreateAsync(Ticket ticket);
    Task<bool> UpdateAsync(Ticket ticket); Task<bool> DeleteAsync(int id); Task<List<Ticket>> GetByStatusAsync(string status);
}
