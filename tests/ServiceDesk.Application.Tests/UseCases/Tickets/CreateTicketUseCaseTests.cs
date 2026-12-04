using Moq;
using ServiceDesk.Application.DTOs.Tickets;
using ServiceDesk.Application.UseCases.Tickets;
using ServiceDesk.Application.Interfaces;
using ServiceDesk.Domain.Entities;
using ServiceDesk.Domain.Enums;

namespace ServiceDesk.Application.Tests.UseCases.Tickets;

public class CreateTicketUseCaseTests
{
    #region Test Helpers

    private static CreateTicketRequest CreateValidRequest(
        string title = "Network issue",
        string description = "Description of the network issue",
        TicketPriority priority = TicketPriority.High)
    {
        return new CreateTicketRequest(
            title,
            description,
            priority
        );
    }

    private static CreateTicketUseCase CreateUseCase(
        Mock<ITicketRepository> repositoryMock)
    {
        return new CreateTicketUseCase(
            repositoryMock.Object
        );
    }

    #endregion

    #region Success Scenarios

    [Fact]
    public async Task ExecuteAsync_ValidRequest_ShouldCreateTicket()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();

        repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Ticket>()))
            .Returns(Task.CompletedTask);

        var useCase = CreateUseCase(repositoryMock);
        var request = CreateValidRequest();

        // Act
        var response = await useCase.ExecuteAsync(request);

        // Assert
        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal(request.Title, response.Title);
        Assert.Equal(request.Description, response.Description);
        Assert.Equal(request.Priority, response.Priority);
        Assert.Equal(TicketStatus.Open, response.Status);
        Assert.Null(response.UpdatedAt);
        Assert.Null(response.ClosedAt);

        repositoryMock.Verify(
            r => r.AddAsync(It.Is<Ticket>(t =>
                t.Id == response.Id &&
                t.Title == request.Title &&
                t.Description == request.Description &&
                t.Priority == request.Priority &&
                t.Status == TicketStatus.Open
            )),
            Times.Once()
        );

        repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Ticket>()),
            Times.Once()
        );
    }

    #endregion

    #region Validation Scenarios

    [Fact]
    public async Task ExecuteAsync_InvalidTitle_ShouldNotCreateTicket()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();

        var useCase = CreateUseCase(repositoryMock);
        var request = CreateValidRequest(title: "");

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => useCase.ExecuteAsync(request)
        );

        Assert.Equal("title", exception.ParamName);

        repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Ticket>()),
            Times.Never()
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
            .Setup(r => r.AddAsync(It.IsAny<Ticket>()))
            .ThrowsAsync(expectedException);

        var useCase = CreateUseCase(repositoryMock);
        var request = CreateValidRequest();

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => useCase.ExecuteAsync(request)
        );

        Assert.Same(expectedException, exception);

        repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Ticket>()),
            Times.Once()
        );
    }

    #endregion

    #region Persistence Scenarios

    [Fact]
    public async Task ExecuteAsync_ShouldPersistCorrectTicket()
    {
        // Arrange
        var repositoryMock = new Mock<ITicketRepository>();

        Ticket? capturedTicket = null;

        repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Ticket>()))
            .Callback<Ticket>(ticket => capturedTicket = ticket)
            .Returns(Task.CompletedTask);

        var useCase = CreateUseCase(repositoryMock);
        var request = CreateValidRequest();

        // Act
        var response = await useCase.ExecuteAsync(request);

        // Assert
        Assert.NotNull(capturedTicket);
        Assert.NotEqual(Guid.Empty, capturedTicket.Id);

        Assert.Equal(response.Id, capturedTicket.Id);
        Assert.Equal(request.Title, capturedTicket.Title);
        Assert.Equal(request.Description, capturedTicket.Description);
        Assert.Equal(request.Priority, capturedTicket.Priority);
        Assert.Equal(TicketStatus.Open, capturedTicket.Status);
        Assert.Equal(response.CreatedAt, capturedTicket.CreatedAt);

        Assert.Null(capturedTicket.UpdatedAt);
        Assert.Null(capturedTicket.ClosedAt);

        repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Ticket>()),
            Times.Once()
        );
    }

    #endregion
}