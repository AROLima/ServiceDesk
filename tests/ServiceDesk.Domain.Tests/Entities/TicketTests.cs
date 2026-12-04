using ServiceDesk.Domain.Entities;
using ServiceDesk.Domain.Enums;
using Xunit;

namespace ServiceDesk.Domain.Tests.Entities;

public class TicketTests
{
    // <summary>
    // Tests that the constructor creates a ticket with an open status.
    // </summary>
    [Fact]
     public void Constructor_ShouldCreateTicketWithOpenStatus()
    {
        // Arrange
       var title = "Network issue";
       var description = "Computer not connecting to network";
       var priority = TicketPriority.High;

        // Act
        var ticket = new Ticket(title, description, priority);

        // Assert
        Assert.Equal(TicketStatus.Open, ticket.Status);
    }

    // <summary>
    // Tests that the constructor throws an exception when the title is empty.
    // </summary>
    [Fact]
    public void Constructor_ShouldThrowException_WhenTitleIsEmpty()
    {
        // Arrange
        var title = "";
        var description = "Computer not connecting to network";
        var priority = TicketPriority.High;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Ticket(title, description, priority));
    }

    // <summary>
    // Tests that the constructor throws an exception when the description is empty.
    // </summary>
    [Fact]
    public void Constructor_ShouldThrowException_WhenDescriptionIsEmpty()
    {
        // Arrange
        var title = "Network issue";
        var description = "";
        var priority = TicketPriority.High;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Ticket(title, description, priority));
    }
    
    // <summary>
    // Tests that the constructor throws an exception when the description is invalid.
    // </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_ShouldThrowException_WhenDescriptionIsInvalid(string? description)
    {
        // Arrange
        var title = "Network issue";
        var priority = TicketPriority.High;

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() => new Ticket(title, description!, priority));
    }
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_ShouldThrowException_WhenTitleIsInvalid(string? title)
    {
        // Arrange
        var description = "Computer not connecting to network";
        var priority = TicketPriority.High;

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() => new Ticket(title!, description, priority));
    }
}