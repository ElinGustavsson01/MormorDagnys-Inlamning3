using MormorDagnys.Application.DTOs;
using MormorDagnys.Application.Interfaces;
using MormorDagnys.Domain.Entities;
using MormorDagnys.Domain.Interfaces;

namespace MormorDagnys.Application.Services;

public sealed class SupplierService(IGenericRepository<Supplier> supplierRepository) : ISupplierService
{
    public async Task<IReadOnlyList<SupplierDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var suppliers = await supplierRepository.GetAllAsync(cancellationToken);
        return suppliers.Select(s => new SupplierDto
        {
            SupplierId = s.SupplierId, Name = s.Name, ContactPerson = s.ContactPerson,
            Phone = s.Phone, Email = s.Email, Street = s.Address?.Street ?? string.Empty,
            PostalCode = s.Address?.PostalCode ?? string.Empty, City = s.Address?.City ?? string.Empty
        }).ToList();
    }

    public async Task AddAsync(SupplierDto supplier, CancellationToken cancellationToken = default)
    {
        ValidateRequired(supplier.Name, "Leverantörens namn");
        ValidateRequired(supplier.Street, "Gatuadress");
        ValidateRequired(supplier.PostalCode, "Postnummer");
        ValidateRequired(supplier.City, "Ort");
        await supplierRepository.AddAsync(new Supplier
        {
            Name = supplier.Name.Trim(), ContactPerson = supplier.ContactPerson.Trim(),
            Phone = supplier.Phone.Trim(), Email = supplier.Email.Trim(),
            Address = new Address { Street = supplier.Street.Trim(), PostalCode = supplier.PostalCode.Trim(), City = supplier.City.Trim() }
        }, cancellationToken);
    }

    public Task DeleteAsync(int supplierId, CancellationToken cancellationToken = default) => supplierRepository.DeleteAsync(supplierId, cancellationToken);

    private static void ValidateRequired(string value, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException($"{field} måste anges.");
    }
}
