namespace Mediatron.Sample;

public record DeleteProductCommand(int ProductId) : IRequest;