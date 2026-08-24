using System;

namespace Mediatron.UnitTest;

public class DeleteProductCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Delete_Product_Successfully_When_Command_Is_Valid()
    {
        // Arrange 
        var handler = new Mediatron.Sample.DeleteProductCommandHandler();
        
        var command = new Mediatron.Sample.DeleteProductCommand(101);

        var cancellationToken = CancellationToken.None;

        // Act 
        Func<Task> act = async () => await handler.Handle(command, cancellationToken);

        // Assert 
        await act.Should().NotThrowAsync();
    }
}