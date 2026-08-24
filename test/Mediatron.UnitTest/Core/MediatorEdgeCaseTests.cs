using System;

using Microsoft.Extensions.DependencyInjection;

namespace Mediatron.UnitTest;

public class MediatorEdgeCaseTests
{
    private record MultiHandlerRequest : IRequest<int>;

    private class FirstHandler : IRequestHandler<MultiHandlerRequest, int>
    {
        public Task<int> Handle(MultiHandlerRequest request, CancellationToken cancellationToken) => Task.FromResult(1);
    }

    private class SecondHandler : IRequestHandler<MultiHandlerRequest, int>
    {
        public Task<int> Handle(MultiHandlerRequest request, CancellationToken cancellationToken) => Task.FromResult(2);
    }

    [Fact]
    public async Task SendAsync_Should_Throw_InvalidOperationException_When_Multiple_Handlers_Found()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddTransient<IRequestHandler<MultiHandlerRequest, int>, FirstHandler>();

        services.AddTransient<IRequestHandler<MultiHandlerRequest, int>, SecondHandler>();

        var serviceProvider = services.BuildServiceProvider();

        var mediator = new Mediator(serviceProvider);

        // Act
        Func<Task> act = async () => await mediator.SendAsync<MultiHandlerRequest, int>(new MultiHandlerRequest());

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Multiple handlers found*"); 
    }


    private record OrphanNotification : INotification;

    [Fact]
    public async Task PublishAsync_Should_Not_Throw_When_No_Handlers_Registered()
    {
        // Arrange
        var services = new ServiceCollection();

        var serviceProvider = services.BuildServiceProvider();

        var mediator = new Mediator(serviceProvider);

        var notification = new OrphanNotification();

        // Act
        Func<Task> act = async () => await mediator.PublishAsync(notification, CancellationToken.None);

        // Assert
        await act.Should().NotThrowAsync();
    }
}