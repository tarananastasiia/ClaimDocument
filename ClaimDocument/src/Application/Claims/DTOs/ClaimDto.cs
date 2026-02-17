using ClaimDocument.Domain.Enums;

namespace ClaimDocument.Application.Claims.DTOs;

public class ClaimDto
{
    public int Id { get; set; }
    public string Number { get; set; }
    public ClaimType Type { get; set; }
    public ClaimStatus Status { get; set; }
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public List<AttachmentDto> Attachments { get; set; } = new();
    public DateTime CreatedOn { get; set; }
}

public class AttachmentDto
{
    public string DocumentName { get; set; }
    public string DocumentPath { get; set; }
}
