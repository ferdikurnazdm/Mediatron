namespace Mediatron.Sample;

public record ProductCreatedEvent(int ProductId, string ProductName) 
    : INotification;