using ClaimDocument.Application.Claims.DTOs;
using ClaimDocument.Application.Common.Interfaces;

namespace ClaimDocument.Application.Claims.Queries;

public record GetClaimByIdQuery(int Id) : IRequest<ClaimDto>;

public class GetClaimByIdQueryHandler : IRequestHandler<GetClaimByIdQuery, ClaimDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetClaimByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ClaimDto> Handle(
    GetClaimByIdQuery request,
    CancellationToken cancellationToken)
    {
        return await _context.Claims
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new ClaimDto
            {
                Id = x.Id,
                Number = x.Number.Value,
                Type = x.Type,
                Status = x.Status,
                Description = x.Description,
                Amount = x.Amount,

                Attachments = x.Documents
                    .Select(a => new AttachmentDto
                    {
                        DocumentName = a.DocumentName,
                        DocumentPath = a.DocumentPath
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}

