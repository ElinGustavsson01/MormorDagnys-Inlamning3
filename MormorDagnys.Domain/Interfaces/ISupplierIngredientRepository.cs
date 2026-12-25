using MormorDagnys.Domain.Entities;

namespace MormorDagnys.Domain.Interfaces;


public interface ISupplierIngredientRepository : IGenericRepository<SupplierIngredient>
{
    Task<int> AddWithIngredientAsync(string ingredientName, SupplierIngredient entity, CancellationToken cancellationToken = default);
}
