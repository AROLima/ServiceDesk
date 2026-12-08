using ServiceDesk.Application.Interfaces;
using ServiceDesk.Application.DTOs.Tickets;
using ServiceDesk.Application.Mappings;

namespace ServiceDesk.Application.UseCases.Tickets;

public class GetAllTicketsUseCase(ITicketRepository repository)
{
    public async Task <IReadOnlyList<TicketResponse>> ExecuteAsync()
    {
        var tickets = await repository.GetAllAsync();
        return tickets
        .Select(ticket => ticket.ToResponse())
        .ToList();
    }
}
