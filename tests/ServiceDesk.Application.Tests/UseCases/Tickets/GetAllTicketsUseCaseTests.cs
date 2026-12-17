using Xunit;
using Moq;
using ServiceDesk.Application.DTOs.Tickets;
using ServiceDesk.Application.Interfaces;
using ServiceDesk.Application.UseCases.Tickets;
using ServiceDesk.Domain.Entities;
using ServiceDesk.Domain.Enums;

namespace ServiceDesk.Application.Tests.UseCases.Tickets;

public class GetAllTicketsUseCaseTests
{
    #region Test Helpers

    private static Ticket CreateValidTicket(
        string title = "Network issue",
        string description = "Computer without internet",
        TicketPriority priority = TicketPriority.High)
    {
        return new Ticket(title, description, priority);
    }

    private static GetAllTicketsUseCase CreateUseCase(
        Mock<ITicketRepository> repositoryMock)
    {
        return new GetAllTicketsUseCase(repositoryMock.Object);
    }

    private static void AssertTicketResponse(
        Ticket expected,
        TicketResponse actual)
    {
        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal(expected.Title, actual.Title);
        Assert.Equal(expected.Description, actual.Description);
        Assert.Equal(expected.Priority, actual.Priority);
        Assert.Equal(expected.Status, actual.Status);
        Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        Assert.Equal(expected.UpdatedAt, actual.UpdatedAt);
        Assert.Equal(expected.ClosedAt, actual.ClosedAt);
    }

    #endregion

    #region Success Scenarios

    [Fact]
    public async Task ExecuteAsync_ExistingTickets_ShouldReturnResponses()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();

        var ticket1 = CreateValidTicket();

        var ticket2 = CreateValidTicket(
            title: "Printer issue",
            priority: TicketPriority.Low
        );

        var ticket3 = CreateValidTicket(
            title: "Server unavailable",
            priority: TicketPriority.Critical
        );

        ticket2.StartProgress();
        ticket3.Cancel();

        IReadOnlyList<Ticket> tickets = new List<Ticket>
        {
            ticket1,
            ticket2,
            ticket3
        };

        repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(tickets);

        var useCase = CreateUseCase(repositoryMock);

        // Act
        var responses = await useCase.ExecuteAsync();

        // Assert
        Assert.Collection(
            responses,
            response => AssertTicketResponse(ticket1, response),
            response => AssertTicketResponse(ticket2, response),
            response => AssertTicketResponse(ticket3, response)
        );

        repositoryMock.Verify(
            r => r.GetAllAsync(),
            Times.Once()
        );
    }

    #endregion

    #region Empty Collection Scenarios

    [Fact]
    public async Task ExecuteAsync_NoTickets_ShouldReturnEmptyCollection()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();

        repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(Array.Empty<Ticket>());

        var useCase = CreateUseCase(repositoryMock);

        // Act
        var responses = await useCase.ExecuteAsync();

        // Assert
        Assert.Empty(responses);

        repositoryMock.Verify(
            r => r.GetAllAsync(),
            Times.Once()
        );
    }

    #endregion

    #region Repository Failure Scenarios

    [Fact]
    public async Task ExecuteAsync_RepositoryFails_ShouldPropagateException()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();

        var expectedException = new InvalidOperationException(
            "Database unavailable"
        );

        repositoryMock
            .Setup(r => r.GetAllAsync())
            .ThrowsAsync(expectedException);

        var useCase = CreateUseCase(repositoryMock);

        // Act & Assert
        var exception =
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => useCase.ExecuteAsync()
            );

        Assert.Same(expectedException, exception);

        repositoryMock.Verify(
            r => r.GetAllAsync(),
            Times.Once()
        );
    }

    #endregion
}