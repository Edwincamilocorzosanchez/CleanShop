using System;

namespace CleanShop.Domain.ValueObjects;

public class Sku : IEquatable<Sku>
{
    public string Value { get; }
    private Sku(string value) => Value = value.ToUpperInvariant();

    public static Sku Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("SKU vacío");
        return new Sku(value.Trim());
    }

    public bool Equals(Sku? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => obj is Sku other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value;
}
