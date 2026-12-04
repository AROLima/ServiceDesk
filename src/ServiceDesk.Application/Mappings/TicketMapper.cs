using ServiceDesk.Application.DTOs.Tickets;
using ServiceDesk.Domain.Entities;

namespace ServiceDesk.Application.Mappings;

public static class TicketMapper
{
    public static TicketResponse ToResponse(this Ticket ticket) =>
        new TicketResponse(
            ticket.Id,
            ticket.Title,
            ticket.Description,
            ticket.Status,
            ticket.Priority,
            ticket.CreatedAt,
            ticket.UpdatedAt,
            ticket.ClosedAt
        );
}
