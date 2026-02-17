namespace ClaimDocument.Application.Claims.Commands.UpdateClaim;

public class UpdateClaimCommand
{
    public int Id { get; init; }
    public string Description { get; init; }
    public decimal Amount { get; init; }
    public decimal DocumentName { get; init; }
    public decimal DocumentPath { get; init; }
}
