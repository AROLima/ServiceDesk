
using ServiceDesk.Domain.Entities;
using ServiceDesk.Domain.Enums;
namespace ServiceDesk.Domain.Tests.Entities;

public class TicketTests
{
    #region Test Helpers

    private static Ticket CreateValidTicket(
        string title = "Network problem",
        string description = "Computer without internet",
        TicketPriority priority = TicketPriority.High)
    {
        return new Ticket(title, description, priority);
    }

    private static Ticket CreateInProgressTicket()
    {
        var ticket = CreateValidTicket();
        ticket.StartProgress();

        return ticket;
    }

    private static Ticket CreateResolvedTicket()
    {
        var ticket = CreateInProgressTicket();
        ticket.Resolve();

        return ticket;
    }

    private static Ticket CreateClosedTicket()
    {
        var ticket = CreateResolvedTicket();
        ticket.Close();

        return ticket;
    }

    private static Ticket CreateCancelledTicket()
    {
        var ticket = CreateValidTicket();
        ticket.Cancel();

        return ticket;
    }

    private static Ticket CreateTicketWithStatus(TicketStatus status)
    {
        return status switch
        {
            TicketStatus.Open => CreateValidTicket(),
            TicketStatus.InProgress => CreateInProgressTicket(),
            TicketStatus.Resolved => CreateResolvedTicket(),
            TicketStatus.Closed => CreateClosedTicket(),
            TicketStatus.Cancelled => CreateCancelledTicket(),

            _ => throw new ArgumentOutOfRangeException(nameof(status))
        };
    }

    #endregion

    #region Constructor Tests

    [Fact]
    public void Constructor_ShouldCreateTicketWithValidData()
    {
        // Arrange
        var title = "Network issue";
        var description = "Computer not connecting to network";
        var priority = TicketPriority.High;

        // Act
        var ticket = new Ticket(title, description, priority);

        // Assert
        Assert.NotEqual(Guid.Empty, ticket.Id);
        Assert.Equal(title, ticket.Title);
        Assert.Equal(description, ticket.Description);
        Assert.Equal(priority, ticket.Priority);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Null(ticket.UpdatedAt);
        Assert.Null(ticket.ClosedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_ShouldThrowException_WhenTitleIsInvalid(
        string? title)
    {
        // Arrange
        var description = "Computer without internet";
        var priority = TicketPriority.High;

        // Act & Assert
        var exception = Assert.ThrowsAny<ArgumentException>(() =>
            new Ticket(title!, description, priority)
        );

        Assert.Equal("title", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_ShouldThrowException_WhenDescriptionIsInvalid(
        string? description)
    {
        // Arrange
        var title = "Network problem";
        var priority = TicketPriority.High;

        // Act & Assert
        var exception = Assert.ThrowsAny<ArgumentException>(() =>
            new Ticket(title, description!, priority)
        );

        Assert.Equal("description", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public void Constructor_ShouldThrowException_WhenPriorityIsInvalid(
        int priority)
    {
        // Arrange
        var title = "Network problem";
        var description = "Computer without internet";
        var invalidPriority = (TicketPriority)priority;

        // Act & Assert
        var exception = Assert.ThrowsAny<ArgumentException>(() =>
            new Ticket(title, description, invalidPriority)
        );

        Assert.Equal("priority", exception.ParamName);
    }

    #endregion

    #region StartProgress Tests

    [Fact]
    public void StartProgress_ShouldChangeStatusToInProgress()
    {
        // Arrange
        var ticket = CreateValidTicket();

        // Act
        ticket.StartProgress();

        // Assert
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.NotNull(ticket.UpdatedAt);
        Assert.True(ticket.UpdatedAt >= ticket.CreatedAt);
        Assert.Null(ticket.ClosedAt);
    }

    [Theory]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    [InlineData(TicketStatus.Cancelled)]
    public void StartProgress_ShouldThrowException_WhenStatusIsInvalid(
        TicketStatus status)
    {
        // Arrange
        var ticket = CreateTicketWithStatus(status);
        var previousUpdatedAt = ticket.UpdatedAt;
        var previousClosedAt = ticket.ClosedAt;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            ticket.StartProgress()
        );

        Assert.Equal(status, ticket.Status);
        Assert.Equal(previousUpdatedAt, ticket.UpdatedAt);
        Assert.Equal(previousClosedAt, ticket.ClosedAt);
    }

    #endregion

    #region Resolve Tests

    [Fact]
    public void Resolve_ShouldChangeStatusToResolved()
    {
        // Arrange
        var ticket = CreateInProgressTicket();
        var previousUpdatedAt = ticket.UpdatedAt;

        // Act
        ticket.Resolve();

        // Assert
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.NotNull(ticket.UpdatedAt);
        Assert.True(ticket.UpdatedAt >= previousUpdatedAt);
        Assert.Null(ticket.ClosedAt);
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    [InlineData(TicketStatus.Cancelled)]
    public void Resolve_ShouldThrowException_WhenStatusIsInvalid(
        TicketStatus status)
    {
        // Arrange
        var ticket = CreateTicketWithStatus(status);
        var previousUpdatedAt = ticket.UpdatedAt;
        var previousClosedAt = ticket.ClosedAt;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            ticket.Resolve()
        );

        Assert.Equal(status, ticket.Status);
        Assert.Equal(previousUpdatedAt, ticket.UpdatedAt);
        Assert.Equal(previousClosedAt, ticket.ClosedAt);
    }

    #endregion

    #region Close Tests

    [Fact]
    public void Close_ShouldChangeStatusToClosed()
    {
        // Arrange
        var ticket = CreateResolvedTicket();

        // Act
        ticket.Close();

        // Assert
        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.NotNull(ticket.ClosedAt);
        Assert.NotNull(ticket.UpdatedAt);
        Assert.Equal(ticket.ClosedAt, ticket.UpdatedAt);
        Assert.True(ticket.ClosedAt >= ticket.CreatedAt);
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Closed)]
    [InlineData(TicketStatus.Cancelled)]
    public void Close_ShouldThrowException_WhenStatusIsInvalid(
        TicketStatus status)
    {
        // Arrange
        var ticket = CreateTicketWithStatus(status);
        var previousUpdatedAt = ticket.UpdatedAt;
        var previousClosedAt = ticket.ClosedAt;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            ticket.Close()
        );

        Assert.Equal(status, ticket.Status);
        Assert.Equal(previousUpdatedAt, ticket.UpdatedAt);
        Assert.Equal(previousClosedAt, ticket.ClosedAt);
    }

    #endregion

    #region Cancel Tests

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.InProgress)]
    public void Cancel_ShouldChangeStatusToCancelled(
        TicketStatus status)
    {
        // Arrange
        var ticket = CreateTicketWithStatus(status);

        // Act
        ticket.Cancel();

        // Assert
        Assert.Equal(TicketStatus.Cancelled, ticket.Status);
        Assert.NotNull(ticket.ClosedAt);
        Assert.NotNull(ticket.UpdatedAt);
        Assert.Equal(ticket.ClosedAt, ticket.UpdatedAt);
        Assert.True(ticket.ClosedAt >= ticket.CreatedAt);
    }

    [Theory]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    [InlineData(TicketStatus.Cancelled)]
    public void Cancel_ShouldThrowException_WhenStatusIsInvalid(
        TicketStatus status)
    {
        // Arrange
        var ticket = CreateTicketWithStatus(status);
        var previousUpdatedAt = ticket.UpdatedAt;
        var previousClosedAt = ticket.ClosedAt;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            ticket.Cancel()
        );

        Assert.Equal(status, ticket.Status);
        Assert.Equal(previousUpdatedAt, ticket.UpdatedAt);
        Assert.Equal(previousClosedAt, ticket.ClosedAt);
    }

    #endregion
}
