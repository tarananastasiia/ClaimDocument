using ClaimDocument.Application.Common.Interfaces;
using ClaimDocument.Domain.Enums;
using ClaimDocument.Domain.Events;
using ClaimDocument.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;
using Claim = ClaimDocument.Domain.Entities.Claim;

namespace ClaimDocument.Application.Claims.Commands.CreateClaim;

public class CreateClaimCommand : IRequest<int>
{
    public string Number { get; init; }
    public string Description { get; init; }
    public decimal Amount { get; init; }
    public ClaimType Type { get; set; }
    public IFormFile File { get; set; }
}

public class CreateClaimCommandHandler : IRequestHandler<CreateClaimCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateClaimCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateClaimCommand request, CancellationToken cancellationToken)
    {
        var entity = new Claim(
        new ClaimNumber(request.Number),
        request.Description,
        request.Type,
        request.Amount
    );

        if (request.File is not null)
        {
            var projectRoot = Directory.GetCurrentDirectory();

            var uploadsFolder = Path.Combine(projectRoot, "wwwroot", "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueName = Guid.NewGuid() + "_" + request.File.FileName;
            var fullPath = Path.Combine(uploadsFolder, uniqueName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await request.File.CopyToAsync(stream, cancellationToken);

            var relativePath = Path.Combine("uploads", uniqueName)
                .Replace("\\", "/");

            entity.AddDocument(request.File.FileName, relativePath);
        }

        entity.AddDomainEvent(new ClaimCreatedEvent(entity));

        _context.Claims.Add(entity);

        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

