using ServiceDesk.Domain.Enums;

namespace ServiceDesk.Application.DTOs.Tickets;

public record TicketResponse(
    Guid Id,
    string Title,
    string Description,
    TicketStatus Status,
    TicketPriority Priority,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? ClosedAt
);