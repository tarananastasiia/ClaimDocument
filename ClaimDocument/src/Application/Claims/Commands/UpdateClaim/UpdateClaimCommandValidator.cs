namespace ClaimDocument.Application.Claims.Commands.UpdateClaim;

public class UpdateClaimCommandValidator : AbstractValidator<UpdateClaimCommand>
{
    public UpdateClaimCommandValidator()
    {
        RuleFor(v => v.Description)
            .MaximumLength(200);
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}
