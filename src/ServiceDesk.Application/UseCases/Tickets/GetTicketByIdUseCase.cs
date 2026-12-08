using ServiceDesk.Application.DTOs.Tickets;
using ServiceDesk.Application.Interfaces;
using ServiceDesk.Application.Mappings;

namespace ServiceDesk.Application.UseCases.Tickets;

public class GetTicketByIdUseCase(ITicketRepository repository)
{
    public async Task<TicketResponse?> ExecuteAsync(Guid id)
    {
        var ticket = await repository.GetByIdAsync(id);

        if (ticket is null)
        {
            return null; // or throw an exception if preferred
        }

        return ticket.ToResponse();
    }
}