namespace ClaimDocument.Domain.Entities;

public class Claim : BaseAuditableEntity
{
    public ClaimNumber Number { get; private set; }

    public string Description { get; set; }

    public ClaimType Type { get; set; }
    public SendType SendType { get; set; }

    public ClaimStatus Status { get; private set; } = ClaimStatus.Created;

    public decimal Amount { get; set; }

    private readonly List<ClaimAttachment> _documents = new();
    public IList<ClaimAttachment> Documents => _documents;

    private Claim() { }

    public Claim(
        ClaimNumber number,
        string description,
        ClaimType type,
        decimal amount)
    {
        Number = number ?? throw new ArgumentNullException(nameof(number));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Type = type;
        Amount = amount;

        Status = ClaimStatus.Created;
    }

    public void AddDocument(string name, string path)
    {
        var document = new ClaimAttachment(name, path);
        _documents.Add(document);
    }

    public void RemoveDocument(int documentId)
    {
        var doc = _documents.FirstOrDefault(d => d.Id == documentId);

        if (doc is null)
            throw new InvalidOperationException("Document not found");

        _documents.Remove(doc);
    }
}
