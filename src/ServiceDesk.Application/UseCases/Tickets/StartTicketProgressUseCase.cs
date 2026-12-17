using ServiceDesk.Application.Interfaces;
using ServiceDesk.Application.DTOs.Tickets;
using ServiceDesk.Application.Mappings;

namespace ServiceDesk.Application.UseCases.Tickets;

public class StartTicketProgressUseCase(ITicketRepository repository)
{
    public async Task<TicketResponse?> ExecuteAsync(Guid ticketId)
    {
        var ticket = await repository.GetByIdAsync(ticketId);
        if (ticket is null)
        {
            return null;
        }

        ticket.StartProgress();
        await repository.UpdateAsync(ticket);
        return ticket.ToResponse();
    }
}
