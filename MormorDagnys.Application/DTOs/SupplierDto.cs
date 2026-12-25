namespace MormorDagnys.Application.DTOs;

public sealed class SupplierDto
{
    public int SupplierId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string ContactPerson { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string PostalCode { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public override string ToString() => $"{Name}\n{Street}, {PostalCode} {City}\n{ContactPerson} · {Phone} · {Email}";
}
