namespace Mediatron.Sample.Application.Features.Products.Events;

public sealed record ProductUpdatedEvent(int ProductId) : INotification;
