namespace ClaimDocument.Domain.Events;

public class ClaimSentEvent : BaseEvent
{
    public ClaimSentEvent(Claim model)
    {
        Claim = model;
    }

    public Claim Claim { get; }
}
