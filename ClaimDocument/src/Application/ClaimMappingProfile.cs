using ClaimDocument.Application.Claims.DTOs;
using ClaimDocument.Domain.Entities;

namespace ClaimDocument.Application;

public class ClaimMappingProfile : Profile
{
    public ClaimMappingProfile()
    {
        CreateMap<Claim, ClaimDto>()
            .ForMember(d => d.Number,
                opt => opt.MapFrom(s => s.Number.Value));

        CreateMap<ClaimAttachment, AttachmentDto>();
    }
}
