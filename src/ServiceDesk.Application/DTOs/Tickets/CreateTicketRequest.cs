using ServiceDesk.Domain.Enums;
 
 namespace ServiceDesk.Application.DTOs.Tickets;

 public record CreateTicketRequest(
     string Title,
     string Description,
     TicketPriority Priority
 );