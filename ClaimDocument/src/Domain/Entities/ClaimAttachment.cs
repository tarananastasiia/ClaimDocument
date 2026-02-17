namespace ClaimDocument.Domain.Entities;

public class ClaimAttachment : BaseAuditableEntity
{
    public string DocumentName { get; private set; }
    public string DocumentPath { get; private set; }

    public int ClaimId { get; private set; }
    public Claim Claim { get; private set; } = null!;

    private ClaimAttachment() { }

    public ClaimAttachment(string documentName, string documentPath)
    {
        if (string.IsNullOrWhiteSpace(documentName))
            throw new ArgumentException("Document name is required");

        if (string.IsNullOrWhiteSpace(documentPath))
            throw new ArgumentException("Document path is required");

        DocumentName = documentName;
        DocumentPath = documentPath;
    }
}

