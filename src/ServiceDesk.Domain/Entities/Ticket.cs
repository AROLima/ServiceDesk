using ServiceDesk.Domain.Enums;

namespace ServiceDesk.Domain.Entities;

public class Ticket
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public TicketStatus Status { get; private set; }
    public TicketPriority Priority { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }


    public Ticket(
        string title,
        string description,
        TicketPriority priority
    )
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be null or whitespace.", nameof(title));
        }
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be null or whitespace.", nameof(description));
        }
        if (!Enum.IsDefined(typeof(TicketPriority), priority))
        {
            throw new ArgumentException("Invalid priority.", nameof(priority));
        }
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        Priority = priority;
        Status = TicketStatus.Open;
        CreatedAt = DateTime.UtcNow;
    }

    public void StartProgress()
    {
        if(Status != TicketStatus.Open)
            throw new InvalidOperationException("Only open tickets can be started.");

        Status = TicketStatus.InProgress;   
        UpdatedAt = DateTime.UtcNow;
    }
    public void Resolve()
    {
        if (Status != TicketStatus.InProgress)
            throw new InvalidOperationException("Only tickets in progress can be resolved.");

        Status = TicketStatus.Resolved;
        UpdatedAt = DateTime.UtcNow;
    }
    public void Close()
    {
        if (Status != TicketStatus.Resolved)
            throw new InvalidOperationException("Only resolved tickets can be closed.");

        Status = TicketStatus.Closed;
        ClosedAt = DateTime.UtcNow;
        UpdatedAt = ClosedAt;
    }

    public void Cancel()
    {
        if(Status != TicketStatus.Open &&
           Status != TicketStatus.InProgress)
            throw new InvalidOperationException("Only open or in-progress tickets can be cancelled.");

        Status = TicketStatus.Cancelled;
        ClosedAt = DateTime.UtcNow;
        UpdatedAt = ClosedAt;
    }

}
