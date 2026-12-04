using ServiceDesk.Domain.Entities;

namespace ServiceDesk.Application.Interfaces;

public interface ITicketRepository
{
    Task AddAsync(Ticket ticket);
    Task<Ticket?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Ticket>> GetAllAsync();

    Task UpdateAsync(Ticket ticket);
    Task DeleteAsync(Ticket ticket);

}