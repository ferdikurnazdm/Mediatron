using Mediatron.Sample.Application.Features.Products.Events;

using Microsoft.Extensions.DependencyInjection;

namespace Mediatron.UnitTest.Features.Notifications;

public class ProductCreatedEventTests
{
    [Fact]
    public async Task PublishAsync_Should_Trigger_All_Registered_Notification_Handlers()
    {
        // Arrange 
        ServiceCollection services = new();

        ProductCreatedEvent notification = new(101, "Gaming Laptop");

        INotificationHandler<ProductCreatedEvent> stockHandlerMock = Substitute.For<INotificationHandler<ProductCreatedEvent>>();

        INotificationHandler<ProductCreatedEvent> emailHandlerMock = Substitute.For<INotificationHandler<ProductCreatedEvent>>();

        _ = services.AddTransient(_ => stockHandlerMock);

        _ = services.AddTransient(_ => emailHandlerMock);

        ServiceProvider serviceProvider = services.BuildServiceProvider();

        Mediator mediator = new(serviceProvider);

        // Act 
        await mediator.PublishAsync(notification, CancellationToken.None);

        // Assert 
        await stockHandlerMock.Received(1).Handle(
            Arg.Is<ProductCreatedEvent>(e => e.ProductId == 101 && e.ProductName == "Gaming Laptop"),
            Arg.Any<CancellationToken>()
        );

        await emailHandlerMock.Received(1).Handle(
            Arg.Is<ProductCreatedEvent>(e => e.ProductId == 101 && e.ProductName == "Gaming Laptop"),
            Arg.Any<CancellationToken>()
        );
    }
}