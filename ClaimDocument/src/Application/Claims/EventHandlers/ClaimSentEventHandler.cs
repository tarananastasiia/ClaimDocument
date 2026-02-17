using ClaimDocument.Domain.Events;
using Microsoft.Extensions.Logging;

namespace ClaimDocument.Application.Claims.EventHandlers;

public class ClaimSentEventHandler : INotificationHandler<ClaimSentEvent>
{
    private readonly ILogger<ClaimSentEventHandler> _logger;

    public ClaimSentEventHandler(ILogger<ClaimSentEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ClaimSentEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Started: {nameof(ClaimSentEventHandler).ToString()}");

        return Task.CompletedTask;
    }
}
