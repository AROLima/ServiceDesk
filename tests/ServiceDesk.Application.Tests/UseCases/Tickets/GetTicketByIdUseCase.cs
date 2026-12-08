using Xunit;
using Moq;
using ServiceDesk.Application.Interfaces;
using ServiceDesk.Application.UseCases.Tickets;
using ServiceDesk.Domain.Entities;
using ServiceDesk.Domain.Enums;

namespace ServiceDesk.Application.Tests.UseCases.Tickets;

public class GetTicketByIdUseCaseTests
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

    private static GetTicketByIdUseCase CreateUseCase(
        Mock<ITicketRepository> repositoryMock)
    {
        return new GetTicketByIdUseCase(
            repositoryMock.Object
        );
    }

    #endregion

    #region Success Scenarios

    [Fact]
    public async Task ExecuteAsync_ExistingTicket_ShouldReturnTicketResponse()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();
        var ticket = CreateValidTicket();

        repositoryMock
            .Setup(r => r.GetByIdAsync(ticket.Id))
            .ReturnsAsync(ticket);

        var useCase = CreateUseCase(repositoryMock);

        // Act
        var response = await useCase.ExecuteAsync(ticket.Id);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(ticket.Id, response.Id);
        Assert.Equal(ticket.Title, response.Title);
        Assert.Equal(ticket.Description, response.Description);
        Assert.Equal(ticket.Priority, response.Priority);
        Assert.Equal(ticket.Status, response.Status);
        Assert.Equal(ticket.CreatedAt, response.CreatedAt);
        Assert.Equal(ticket.UpdatedAt, response.UpdatedAt);
        Assert.Equal(ticket.ClosedAt, response.ClosedAt);

        repositoryMock.Verify(
            r => r.GetByIdAsync(ticket.Id),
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
    }

    #endregion

    #region Repository Failure Scenarios

    [Fact]
    public async Task ExecuteAsync_RepositoryFails_ShouldPropagateException()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();
        var id = Guid.NewGuid();

        var expectedException = new InvalidOperationException(
            "Database unavailable"
        );

        repositoryMock
            .Setup(r => r.GetByIdAsync(id))
            .ThrowsAsync(expectedException);

        var useCase = CreateUseCase(repositoryMock);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => useCase.ExecuteAsync(id)
        );

        Assert.Same(expectedException, exception);

        repositoryMock.Verify(
            r => r.GetByIdAsync(id),
            Times.Once()
        );
    }

    #endregion
}