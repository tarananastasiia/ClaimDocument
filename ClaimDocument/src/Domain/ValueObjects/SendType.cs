using System;
using System.Collections.Generic;
using System.Text;

namespace ClaimDocument.Domain.ValueObjects;

public class SendType : ValueObject
{
    public string Value { get; private set; } = null!;

    private SendType() { }
    private SendType(string value)
    {
        Value = value;
    }

    public static SendType Web => new("Web");
    public static SendType Email => new("Email");
    public static SendType Post => new("Post");

    public static SendType From(string value)
    {
        return value switch
        {
            "Web" => Web,
            "Email" => Email,
            "Post" => Post,
            _ => throw new ArgumentException("Invalid SendType")
        };
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
