using MormorDagnys.Application.DTOs;

namespace MormorDagnys.Application.Interfaces;

public interface IRawMaterialService
{
    Task<IReadOnlyList<RawMaterialDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(string name, string articleNumber, decimal pricePerKg, int? supplierId, CancellationToken cancellationToken = default);
    Task UpdatePriceAsync(int supplierIngredientId, decimal pricePerKg, CancellationToken cancellationToken = default);
    Task UpdateSupplierAsync(int supplierIngredientId, int? supplierId, CancellationToken cancellationToken = default);
}
