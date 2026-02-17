namespace ClaimDocument.Domain.ValueObjects;

public sealed class ClaimNumber : ValueObject
{
    public string Value { get; private set; } = null!;
    private ClaimNumber() { }

    public ClaimNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Claim number is required");

        Value = value.Trim();
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
