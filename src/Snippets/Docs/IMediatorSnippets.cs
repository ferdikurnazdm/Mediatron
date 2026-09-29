using System;

using Mediatron;

namespace Snippets.Docs;

public sealed record CreateUserCommand(string Name) : IRequest;

public sealed record GetUserQuery(int UserId) : IRequest<string>;

public sealed record UserCreatedNotification(int UserId) : INotification;

public sealed class MediatorUsage
{
    private readonly IMediator _mediator;

    public MediatorUsage(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task SendCommandAsync(CancellationToken cancellationToken)
    {
        await _mediator.SendAsync(
            new CreateUserCommand("John"),
            cancellationToken);
    }

    public async Task<string> SendQueryAsync(CancellationToken cancellationToken)
    {
        return await _mediator.SendAsync<GetUserQuery, string>(
            new GetUserQuery(1),
            cancellationToken);
    }

    public async Task PublishNotificationAsync(CancellationToken cancellationToken)
    {
        await _mediator.PublishAsync(
            new UserCreatedNotification(1),
            cancellationToken);
    }
}