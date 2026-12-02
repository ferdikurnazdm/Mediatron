namespace Mediatron.Sample.Application.Features.Products.Events;

public record ProductCreatedEvent(int ProductId, string ProductName) : INotification;

public sealed record ProductUpdatedEvent(int ProductId) : INotification;