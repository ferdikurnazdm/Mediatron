using System;

using FluentAssertions;

using Microsoft.Extensions.DependencyInjection;

namespace Mediatron.UnitTest;

public class MediatorTests
{
    private record DummyRequest : IRequest<int>;

    [Fact]
    public async Task SendAsync_Should_Throw_InvalidOperationException_When_Handler_Not_Found()
    {
        // Arrange
        var services = new ServiceCollection();

        var serviceProvider = services.BuildServiceProvider();

        var mediator = new Mediator(serviceProvider);

        // Act
        Func<Task> act = async () => await mediator.SendAsync<DummyRequest, int>(new DummyRequest());

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*No handler found*");
    }
}