using MormorDagnys.Application.DTOs;

namespace MormorDagnys.Application.Interfaces;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(SupplierDto supplier, CancellationToken cancellationToken = default);
    Task DeleteAsync(int supplierId, CancellationToken cancellationToken = default);
}
