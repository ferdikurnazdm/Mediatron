namespace Mediatron.SourceGenerators.UnitTest.Runtime;

public sealed partial class NotificationRuntimeTests
{
    [Fact]
    public async Task PublishAsync_WhenNotificationHasNoHandlers_CompletesSuccessfully()
    {
        // Act
        bool result = await ExecuteAsync<bool>("PublishWithoutHandlers");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task PublishAsync_WhenNotificationHasMultipleHandlers_ExecutesAllHandlers()
    {
        // Act
        string[] result = await ExecuteAsync<string[]>("PublishWithMultipleHandlers");

        // Assert
        _ = result.Should().Equal(
            "FirstStarted",
            "FirstCompleted",
            "SecondStarted",
            "SecondCompleted");
    }

    [Fact]
    public async Task PublishAsync_WhenFirstHandlerIsRunning_WaitsBeforeExecutingSecondHandler()
    {
        // Act
        (bool secondStartedEarly, bool publishCompletedEarly, string[] executions) =
            await ExecuteAsync<(bool, bool, string[])>("VerifySequentialExecution");

        // Assert
        _ = secondStartedEarly.Should().BeFalse();

        _ = publishCompletedEarly.Should().BeFalse();

        _ = executions.Should().Equal(
            "FirstStarted",
            "FirstCompleted",
            "SecondStarted",
            "SecondCompleted");
    }

    [Fact]
    public async Task PublishAsync_WhenHandlerThrowsException_PropagatesOriginalException()
    {
        // Act
        (bool sameException, string message, string[] executions) =
            await ExecuteAsync<(bool, string, string[])>("PublishWithException");

        // Assert
        _ = sameException.Should().BeTrue();

        _ = message.Should().Be("Notification handler failed.");

        _ = executions.Should().Equal("FirstHandler");
    }

    [Fact]
    public async Task PublishAsync_WhenHandlerThrowsException_DoesNotExecuteRemainingHandlers()
    {
        // Act
        (bool sameException, string message, string[] executions) =
            await ExecuteAsync<(bool, string, string[])>("PublishWithException");

        // Assert
        _ = sameException.Should().BeTrue();

        _ = message.Should().NotBeNullOrWhiteSpace();

        _ = executions.Should().NotContain("SecondHandler");
    }

    [Fact]
    public async Task PublishAsync_WhenHandlerIsCancelled_PropagatesOriginalCancellationToken()
    {
        // Act
        (bool cancelled, bool sameToken) =
            await ExecuteAsync<(bool, bool)>("PublishWithCancellation");

        // Assert
        _ = cancelled.Should().BeTrue();

        _ = sameToken.Should().BeTrue();
    }

    [Fact]
    public async Task PublishAsync_WhenCancellationTokenIsNotProvided_PassesDefaultToken()
    {
        // Act
        bool result = await ExecuteAsync<bool>("PublishWithDefaultToken");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task PublishAsync_WhenCancellationTokenIsProvided_PassesTokenToAllHandlers()
    {
        // Act
        bool result = await ExecuteAsync<bool>("PublishWithProvidedToken");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task PublishAsync_WhenHandlerIsRegisteredManually_ExecutesHandler()
    {
        // Act
        string[] result = await ExecuteAsync<string[]>("PublishWithManualHandler");

        // Assert
        _ = result.Should().Equal("ManualHandler");
    }

    [Fact]
    public async Task PublishAsync_WhenAdditionalHandlerIsRegisteredManually_ExecutesAllHandlers()
    {
        // Act
        string[] result = await ExecuteAsync<string[]>("PublishWithAdditionalHandler");

        // Assert
        _ = result.Should().Equal(
            "FirstStarted",
            "FirstCompleted",
            "SecondStarted",
            "SecondCompleted",
            "ManualHandler");
    }

    [Fact]
    public async Task PublishAsync_WhenNotificationIsPublishedTwice_ExecutesHandlersForEachPublish()
    {
        // Act
        string[] result = await ExecuteAsync<string[]>("PublishTwice");

        // Assert
        _ = result.Should().Equal(
            "FirstStarted",
            "FirstCompleted",
            "SecondStarted",
            "SecondCompleted",
            "FirstStarted",
            "FirstCompleted",
            "SecondStarted",
            "SecondCompleted");
    }

    [Fact]
    public async Task PublishAsync_WhenDifferentNotificationIsPublished_DoesNotExecuteUnrelatedHandlers()
    {
        // Act
        string[] result = await ExecuteAsync<string[]>("PublishUnrelatedNotification");

        // Assert
        _ = result.Should().BeEmpty();
    }

    [Fact]
    public async Task AddMediatron_WhenNotificationHandlerIsResolvedWithinSameScope_ReusesInstance()
    {
        // Act
        bool result = await ExecuteAsync<bool>("VerifyScopedHandler");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task AddMediatron_WhenNotificationHandlerIsResolvedFromDifferentScopes_CreatesNewInstance()
    {
        // Act
        bool result = await ExecuteAsync<bool>("VerifyDifferentHandlerScopes");

        // Assert
        _ = result.Should().BeTrue();
    }
}
