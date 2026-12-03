using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Emitters;

public sealed partial class NotificationEmitterTests
{
    private static NotificationDescriptor CreateNotification(
        string notificationType = "global::Application.ProductCreatedEvent")
    {
        return new NotificationDescriptor(
            notificationType,
            "NotificationIdentity");
    }

    private static SyntaxNode Parse(string source)
    {
        return CSharpSyntaxTree.ParseText(
                source,
                cancellationToken: TestContext.Current.CancellationToken)
            .GetRoot(TestContext.Current.CancellationToken);
    }
}
