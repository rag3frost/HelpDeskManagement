using System.Net;
using System.Net.Http.Json;
using HelpDesk.Mvc.Models;
namespace HelpDesk.Mvc.Services;
public class TicketService(HttpClient client) : ITicketService
{
    public async Task<List<Ticket>> GetAllAsync() => await client.GetFromJsonAsync<List<Ticket>>("api/Ticket/All") ?? [];
    public async Task<Ticket?> GetByIdAsync(int id) { var response = await client.GetAsync($"api/Ticket/{id}"); return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<Ticket>() : null; }
    public async Task<Ticket?> CreateAsync(Ticket ticket) { var response = await client.PostAsJsonAsync("api/Ticket", ticket); return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<Ticket>() : null; }
    public async Task<bool> UpdateAsync(Ticket ticket) => (await client.PutAsJsonAsync($"api/Ticket/{ticket.Id}", ticket)).IsSuccessStatusCode;
    public async Task<bool> DeleteAsync(int id) => (await client.DeleteAsync($"api/Ticket/{id}")).IsSuccessStatusCode;
    public async Task<List<Ticket>> GetByStatusAsync(string status) => await client.GetFromJsonAsync<List<Ticket>>($"api/Ticket/Status/{Uri.EscapeDataString(status)}") ?? [];
}
