using Mediatron.SourceGenerators.Utilities;

namespace Mediatron.SourceGenerators.UnitTest.General;

public sealed partial class IncrementalGeneratorTests
{
    private static readonly string NotificationHint =
        HintNameGenerator.CreateNotificationHintName("global::Application.ProductCreatedEvent");

    private const string RegistrationHint = "ServiceCollectionExtensions.g.cs";

    private static readonly string RequestHint =
        HintNameGenerator.CreateRequestHintName("global::Application.ProductQuery");

    private static readonly string DeleteCommandHint =
        HintNameGenerator.CreateRequestHintName("global::Application.DeleteCommand");

    private const string NotificationSource = """

    public sealed record ProductCreatedEvent : INotification;

    internal sealed class ProductCreatedHandler : INotificationHandler<ProductCreatedEvent>
    {
        public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
    """;

    private const string AdditionalNotificationHandlerSource = """

    internal sealed class AdditionalHandler : INotificationHandler<ProductCreatedEvent>
    {
        public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
    """;
}
