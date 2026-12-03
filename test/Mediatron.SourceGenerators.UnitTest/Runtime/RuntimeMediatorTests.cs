namespace Mediatron.SourceGenerators.UnitTest.Runtime;

public sealed partial class RuntimeMediatorTests
{
    [Fact]
    public async Task SendAsync_WhenResponseRequestIsSent_ReturnsHandlerResponse()
    {
        // Act
        int result = await Execute<int>("Response");

        // Assert
        _ = result.Should().Be(42);
    }

    [Fact]
    public async Task SendAsync_WhenVoidRequestIsSent_InvokesHandlerOnce()
    {
        // Act
        int result = await Execute<int>("VoidRequest");

        // Assert
        _ = result.Should().Be(1);
    }

    [Theory]
    [InlineData("MissingHandler", "No handler registered for")]
    [InlineData("DuplicateHandler", "Multiple handlers registered for")]
    [InlineData("MissingVoidHandler", "No handler registered for")]
    [InlineData("DuplicateVoidHandler", "Multiple handlers registered for")]
    public async Task SendAsync_WhenHandlerRegistrationIsInvalid_ThrowsInvalidOperationException(
        string methodName, string expectedMessage)
    {
        // Arrange
        Func<Task> action = () => Execute(methodName);

        // Act & Assert
        _ = await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage(expectedMessage + "*");
    }

    [Theory]
    [InlineData("CancelResponse")]
    [InlineData("CancelVoid")]
    public async Task SendAsync_WhenTokenIsCancelled_PropagatesOriginalToken(string methodName)
    {
        // Arrange
        using CancellationTokenSource source = new();
        source.Cancel();
        Func<Task> action = () => Execute(methodName, source.Token);

        // Act
        OperationCanceledException exception = (await action.Should()
            .ThrowAsync<OperationCanceledException>()).Which;

        // Assert
        _ = exception.CancellationToken.Should().Be(source.Token);
    }

    [Theory]
    [InlineData("CancelResponse")]
    [InlineData("CancelVoid")]
    public async Task SendAsync_WhenHandlerIsRunning_PropagatesCancellation(string methodName)
    {
        // Arrange
        using CancellationTokenSource source = new();

        // Act
        Task task = Execute(methodName, source.Token);
        source.Cancel();
        Func<Task> action = () => task;

        // Assert
        OperationCanceledException exception = (await action.Should()
            .ThrowAsync<OperationCanceledException>()).Which;
        _ = exception.CancellationToken.Should().Be(source.Token);
    }

    [Fact]
    public async Task SendAsync_WhenHandlerFails_PropagatesOriginalException()
    {
        // Arrange
        Func<Task> action = () => Execute("HandlerFailure");

        // Act & Assert
        _ = await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Handler failure");
    }

    [Fact]
    public async Task SendAsync_WhenResolvedWithinSameScope_ReusesScopedInstances()
    {
        // Act
        bool result = await Execute<bool>("SameScope");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task SendAsync_WhenResolvedWithinDifferentScopes_UsesDifferentScopedInstances()
    {
        // Act
        bool result = await Execute<bool>("DifferentScopes");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task SendAsync_WhenHandlerReturnsNull_ReturnsNull()
    {
        // Act
        string? result = await Execute<string?>("NullableResponse");

        // Assert
        _ = result.Should().BeNull();
    }
}
