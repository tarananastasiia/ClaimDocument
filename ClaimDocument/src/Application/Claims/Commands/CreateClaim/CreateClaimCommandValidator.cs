namespace ClaimDocument.Application.Claims.Commands.CreateClaim;

public class CreateClaimCommandValidator : AbstractValidator<CreateClaimCommand>
{
    public CreateClaimCommandValidator()
    {
        RuleFor(v => v.Description)
            .MaximumLength(200);
        RuleFor(x => x.Number).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}
