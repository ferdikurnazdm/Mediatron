using System.Collections.Immutable;

using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

namespace Mediatron.SourceGenerators.Binding;

/// <summary>
/// Binds notifications to their corresponding handlers.
/// </summary>
internal static class NotificationHandlerBinder
{
    public static NotificationHandlerBinderGroup Bind(
        NotificationDescriptor notification,
        NotificationHandlerLookup handlerLookup)
    {
        ImmutableArray<NotificationHandlerDescriptor> handlers =
            handlerLookup.GetHandlers(notification.ServiceIdentity);

        return new NotificationHandlerBinderGroup(
            notification,
            handlers);
    }
}