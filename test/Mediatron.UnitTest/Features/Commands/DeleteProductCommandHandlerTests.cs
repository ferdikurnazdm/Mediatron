using Mediatron.Sample.Application.Features.Products;

namespace Mediatron.UnitTest.Features.Commands;

public class DeleteProductCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Delete_Product_Successfully_When_Command_Is_Valid()
    {
        // Arrange 
        DeleteProductCommandHandler handler = new();

        DeleteProductCommand command = new(101);

        CancellationToken cancellationToken = CancellationToken.None;

        // Act 
        Func<Task> act = async () => await handler.Handle(command, cancellationToken);

        // Assert 
        _ = await act.Should().NotThrowAsync();
    }
}