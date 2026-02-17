using ClaimDocument.Application.Claims.DTOs;
using ClaimDocument.Application.Common.Interfaces;
using ClaimDocument.Application.Common.Mappings;

public class GetClaimsWithPaginationQuery
    : IRequest<PaginatedList<ClaimDto>>
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public GetClaimFilterDto Filters { get; init; } = new();

    public GetClaimsWithPaginationQuery(
        int pageNumber,
        int pageSize,
        GetClaimFilterDto filters = null)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        Filters = filters ?? new GetClaimFilterDto();
    }
}

public class GetClaimsWithPaginationQueryHandler
    : IRequestHandler<GetClaimsWithPaginationQuery, PaginatedList<ClaimDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetClaimsWithPaginationQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<ClaimDto>> Handle(
        GetClaimsWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        var filters = request.Filters;

        var query = _context.Claims
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filters.ClaimNumber))
        {
            query = query.Where(c =>
                c.Number.Value.Contains(filters.ClaimNumber));
        }

        if (filters.Status.HasValue)
            query = query.Where(c =>
                c.Status == filters.Status.Value);

        if (filters.Type.HasValue)
            query = query.Where(c =>
                c.Type == filters.Type.Value);

        if (filters.CreatedFrom.HasValue)
            query = query.Where(c =>
                c.Created >= filters.CreatedFrom.Value.Date);

        if (filters.CreatedTo.HasValue)
        {
            var toDate = filters.CreatedTo.Value.Date.AddDays(1);
            query = query.Where(c => c.Created < toDate);
        }

        return await query
            .OrderByDescending(c => c.Created)
            .ProjectTo<ClaimDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(
                request.PageNumber,
                request.PageSize);
    }
}
