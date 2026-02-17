namespace ClaimDocument.Domain.Events;

public class ClaimCreatedEvent : BaseEvent
{
    public ClaimCreatedEvent(Claim model)
    {
        Claim = model;
    }

    public Claim Claim { get; }
}
