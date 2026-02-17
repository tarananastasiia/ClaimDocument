using ClaimDocument.Domain.Events;
using Microsoft.Extensions.Logging;

namespace ClaimDocument.Application.Claims.EventHandlers;

public class ClaimClosedEventHandler : INotificationHandler<ClaimClosedEvent>
{
    private readonly ILogger<ClaimClosedEventHandler> _logger;

    public ClaimClosedEventHandler(ILogger<ClaimClosedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ClaimClosedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(nameof(ClaimClosedEventHandler).ToString(), notification.GetType().Name);

        return Task.CompletedTask;
    }
}
