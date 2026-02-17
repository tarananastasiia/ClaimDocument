namespace ClaimDocument.Application.Claims.Commands.SendClaim;

public record SendClaimCommand(int Id) : IRequest<bool>;
