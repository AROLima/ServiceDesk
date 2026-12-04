using ServiceDesk.Application.DTOs.Tickets;
using ServiceDesk.Application.Interfaces;
using ServiceDesk.Domain.Entities;
using ServiceDesk.Application.Mappings;

namespace ServiceDesk.Application.UseCases.Tickets;

public class CreateTicketUseCase(ITicketRepository repository)
{
    public async Task<TicketResponse> ExecuteAsync(
        CreateTicketRequest request)
    {
        var ticket = new Ticket(
            request.Title,
            request.Description,
            request.Priority
        );
        await repository.AddAsync(ticket);
        return ticket.ToResponse();
    }
}