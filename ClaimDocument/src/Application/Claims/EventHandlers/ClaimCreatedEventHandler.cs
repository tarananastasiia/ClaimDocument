using ClaimDocument.Domain.Events;
using Microsoft.Extensions.Logging;

namespace ClaimDocument.Application.Claims.EventHandlers;

public class ClaimCreatedEventHandler : INotificationHandler<ClaimCreatedEvent>
{
    private readonly ILogger<ClaimCreatedEventHandler> _logger;

    public ClaimCreatedEventHandler(ILogger<ClaimCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ClaimCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(nameof(ClaimCreatedEventHandler).ToString(), notification.GetType().Name);

        return Task.CompletedTask;
    }
}
