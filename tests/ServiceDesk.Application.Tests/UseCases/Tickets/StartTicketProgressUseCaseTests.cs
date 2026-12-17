using Xunit;
using Moq;
using ServiceDesk.Application.Interfaces;
using ServiceDesk.Application.UseCases.Tickets;
using ServiceDesk.Domain.Entities;
using ServiceDesk.Domain.Enums;

namespace ServiceDesk.Application.Tests.UseCases.Tickets;

public class StartTicketProgressUseCaseTests
{
    #region Test Helpers

    private static Ticket CreateValidTicket()
    {
        return new Ticket(
            "Network issue",
            "Computer without internet",
            TicketPriority.High
        );
    }

    private static StartTicketProgressUseCase CreateUseCase(
        Mock<ITicketRepository> repositoryMock)
    {
        return new StartTicketProgressUseCase(
            repositoryMock.Object
        );
    }

    private static Ticket CreateTicketWithStatus(TicketStatus status)
    {
        var ticket = CreateValidTicket();

        switch (status)
        {
            case TicketStatus.Open:
                break;

            case TicketStatus.InProgress:
                ticket.StartProgress();
                break;

            case TicketStatus.Resolved:
                ticket.StartProgress();
                ticket.Resolve();
                break;

            case TicketStatus.Closed:
                ticket.StartProgress();
                ticket.Resolve();
                ticket.Close();
                break;

            case TicketStatus.Cancelled:
                ticket.Cancel();
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(status));
        }

        return ticket;
    }

    #endregion

    #region Success Scenarios

    [Fact]
    public async Task ExecuteAsync_OpenTicket_ShouldStartProgress()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();
        var ticket = CreateValidTicket();

        Ticket? capturedTicket = null;
        TicketStatus? capturedStatus = null;

        repositoryMock
            .Setup(r => r.GetByIdAsync(ticket.Id))
            .ReturnsAsync(ticket);

        repositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Ticket>()))
            .Callback<Ticket>(t =>
            {
                capturedTicket = t;
                capturedStatus = t.Status;
            })
            .Returns(Task.CompletedTask);

        var useCase = CreateUseCase(repositoryMock);

        // Act
        var response = await useCase.ExecuteAsync(ticket.Id);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(capturedTicket);

        Assert.Same(ticket, capturedTicket);

        Assert.Equal(ticket.Id, response.Id);
        Assert.Equal(ticket.Title, response.Title);
        Assert.Equal(ticket.Description, response.Description);
        Assert.Equal(ticket.Priority, response.Priority);

        Assert.Equal(TicketStatus.InProgress, response.Status);
        Assert.Equal(TicketStatus.InProgress, capturedTicket.Status);
        Assert.Equal(TicketStatus.InProgress, capturedStatus);

        Assert.Equal(ticket.CreatedAt, response.CreatedAt);
        Assert.NotNull(capturedTicket.UpdatedAt);
        Assert.Equal(capturedTicket.UpdatedAt, response.UpdatedAt);

        Assert.Null(capturedTicket.ClosedAt);
        Assert.Null(response.ClosedAt);

        repositoryMock.Verify(
            r => r.GetByIdAsync(ticket.Id),
            Times.Once()
        );

        repositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Ticket>()),
            Times.Once()
        );
    }

    #endregion

    #region Not Found Scenarios

    [Fact]
    public async Task ExecuteAsync_NonExistingTicket_ShouldReturnNull()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();
        var id = Guid.NewGuid();

        repositoryMock
            .Setup(r => r.GetByIdAsync(id))
            .ReturnsAsync((Ticket?)null);

        var useCase = CreateUseCase(repositoryMock);

        // Act
        var response = await useCase.ExecuteAsync(id);

        // Assert
        Assert.Null(response);

        repositoryMock.Verify(
            r => r.GetByIdAsync(id),
            Times.Once()
        );

        repositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Ticket>()),
            Times.Never()
        );
    }

    #endregion

    #region Invalid State Scenarios

    [Theory]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    [InlineData(TicketStatus.Cancelled)]
    public async Task ExecuteAsync_InvalidStatus_ShouldNotUpdateTicket(
        TicketStatus status)
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();
        var ticket = CreateTicketWithStatus(status);

        var previousUpdatedAt = ticket.UpdatedAt;
        var previousClosedAt = ticket.ClosedAt;

        repositoryMock
            .Setup(r => r.GetByIdAsync(ticket.Id))
            .ReturnsAsync(ticket);

        var useCase = CreateUseCase(repositoryMock);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => useCase.ExecuteAsync(ticket.Id)
        );

        Assert.Equal(status, ticket.Status);
        Assert.Equal(previousUpdatedAt, ticket.UpdatedAt);
        Assert.Equal(previousClosedAt, ticket.ClosedAt);

        repositoryMock.Verify(
            r => r.GetByIdAsync(ticket.Id),
            Times.Once()
        );

        repositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Ticket>()),
            Times.Never()
        );
    }

    #endregion

    #region Repository Failure Scenarios

    [Fact]
    public async Task ExecuteAsync_GetByIdFails_ShouldPropagateException()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();
        var id = Guid.NewGuid();

        var expectedException = new InvalidOperationException(
            "Database read failure"
        );

        repositoryMock
            .Setup(r => r.GetByIdAsync(id))
            .ThrowsAsync(expectedException);

        var useCase = CreateUseCase(repositoryMock);

        // Act & Assert
        var exception =
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => useCase.ExecuteAsync(id)
            );

        Assert.Same(expectedException, exception);

        repositoryMock.Verify(
            r => r.GetByIdAsync(id),
            Times.Once()
        );

        repositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Ticket>()),
            Times.Never()
        );
    }

    [Fact]
    public async Task ExecuteAsync_UpdateFails_ShouldPropagateException()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();
        var ticket = CreateValidTicket();

        var expectedException = new InvalidOperationException(
            "Database update failure"
        );

        repositoryMock
            .Setup(r => r.GetByIdAsync(ticket.Id))
            .ReturnsAsync(ticket);

        repositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Ticket>()))
            .ThrowsAsync(expectedException);

        var useCase = CreateUseCase(repositoryMock);

        // Act & Assert
        var exception =
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => useCase.ExecuteAsync(ticket.Id)
            );

        Assert.Same(expectedException, exception);

        repositoryMock.Verify(
            r => r.GetByIdAsync(ticket.Id),
            Times.Once()
        );

        repositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Ticket>()),
            Times.Once()
        );
    }

    #endregion
}