namespace ClaimDocument.Domain.Events;

public class ClaimClosedEvent : BaseEvent
{
    public ClaimClosedEvent(Claim model)
    {
        Claim = model;
    }

    public Claim Claim { get; }
}
