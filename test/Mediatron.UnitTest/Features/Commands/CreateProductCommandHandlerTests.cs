using Mediatron.Sample.Application.Features.Products;
using Mediatron.Sample.Application.Features.Products.Events;

namespace Mediatron.UnitTest.Features.Commands;

public class CreateProductCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Create_Product_And_Publish_Event_When_Command_Is_Valid()
    {
        // Arrange 
        IMediator mediatorMock = Substitute.For<IMediator>();

        CreateProductCommandHandler handler = new(mediatorMock);

        CreateProductCommand command = new("Gaming Laptop", 45000m);

        CancellationToken cancellationToken = CancellationToken.None;

        // Act 
        int result = await handler.Handle(command, cancellationToken);

        // Assert 

        _ = result.Should().Be(101);

        await mediatorMock.Received(1).PublishAsync(
            Arg.Is<ProductCreatedEvent>(e =>
                e.ProductId == 101 && e.ProductName == "Gaming Laptop"
            ),
            cancellationToken
        );
    }
}