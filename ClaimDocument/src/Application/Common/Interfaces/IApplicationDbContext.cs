using ClaimDocument.Domain.Entities;

namespace ClaimDocument.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Claim> Claims { get; }

    DbSet<ClaimAttachment> ClaimAttachments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
