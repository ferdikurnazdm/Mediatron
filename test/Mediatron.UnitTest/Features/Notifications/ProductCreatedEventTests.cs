using System;

using Microsoft.Extensions.DependencyInjection;

namespace Mediatron.UnitTest;

public class ProductCreatedEventTests
{
    [Fact]
    public async Task PublishAsync_Should_Trigger_All_Registered_Notification_Handlers()
    {
        // Arrange 
        var services = new ServiceCollection();

        var notification = new Sample.ProductCreatedEvent(101, "Gaming Laptop");

        var stockHandlerMock = Substitute.For<INotificationHandler<Sample.ProductCreatedEvent>>();

        var emailHandlerMock = Substitute.For<INotificationHandler<Sample.ProductCreatedEvent>>();

        services.AddTransient(_ => stockHandlerMock);

        services.AddTransient(_ => emailHandlerMock);

        var serviceProvider = services.BuildServiceProvider();
        
        var mediator = new Mediator(serviceProvider);

        // Act 
        await mediator.PublishAsync(notification, CancellationToken.None);

        // Assert 
        await stockHandlerMock.Received(1).Handle(
            Arg.Is<Sample.ProductCreatedEvent>(e => e.ProductId == 101 && e.ProductName == "Gaming Laptop"),
            Arg.Any<CancellationToken>()
        );

        await emailHandlerMock.Received(1).Handle(
            Arg.Is<Sample.ProductCreatedEvent>(e => e.ProductId == 101 && e.ProductName == "Gaming Laptop"),
            Arg.Any<CancellationToken>()
        );
    }
}