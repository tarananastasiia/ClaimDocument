using ClaimDocument.Domain.Enums;

namespace ClaimDocument.Application.Claims.DTOs;

public class GetClaimFilterDto
{
    public string ClaimNumber { get; set; }
    public ClaimStatus? Status { get; set; }
    public ClaimType? Type { get; set; }
    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
}
