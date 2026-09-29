using System;

using Mediatron.Sample.Features.Products.CreateProduct;

namespace Mediatron.UnitTest;

public class CreateProductCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Create_Product_And_Publish_Event_When_Command_Is_Valid()
    {
        // Arrange 
        var mediatorMock = Substitute.For<IMediator>();
        
        var handler = new CreateProductCommandHandler(mediatorMock);
        
        var command = new CreateProductCommand("Gaming Laptop", 45000m);

        var cancellationToken = CancellationToken.None;

        // Act 
        var result = await handler.Handle(command, cancellationToken);

        // Assert 
        
        result.Should().Be(101);

        await mediatorMock.Received(1).PublishAsync(
            Arg.Is<Mediatron.Sample.ProductCreatedEvent>(e => 
                e.ProductId == 101 && e.ProductName == "Gaming Laptop"
            ),
            cancellationToken
        );
    }
}