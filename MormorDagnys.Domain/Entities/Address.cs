namespace MormorDagnys.Domain.Entities;

public sealed class Address
{
    public int AddressId { get; set; }
    public int SupplierId { get; set; }
    public string Street { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}
