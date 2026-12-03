namespace Mediatron.Sample.Application.Features.Products.Events;

public record ProductCreatedEvent(Guid ProductId, string ProductName) : INotification;