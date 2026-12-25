using MormorDagnys.Application.DTOs;
using MormorDagnys.Application.Interfaces;
using MormorDagnys.Domain.Entities;
using MormorDagnys.Domain.Interfaces;

namespace MormorDagnys.Application.Services;

public sealed class RawMaterialService(
    IGenericRepository<Ingredient> ingredientRepository,
    ISupplierIngredientRepository supplierIngredientRepository,
    IGenericRepository<Supplier> supplierRepository) : IRawMaterialService
{
    public async Task<IReadOnlyList<RawMaterialDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var ingredients = await ingredientRepository.GetAllAsync(cancellationToken);
        var offers = await supplierIngredientRepository.GetAllAsync(cancellationToken);
        var suppliers = await supplierRepository.GetAllAsync(cancellationToken);
        var ingredientNames = ingredients.ToDictionary(x => x.IngredientId, x => x.Name);
        var supplierNames = suppliers.ToDictionary(x => x.SupplierId, x => x.Name);

        return offers.Select(offer => new RawMaterialDto
        {
            SupplierIngredientId = offer.SupplierIngredientId,
            IngredientId = offer.IngredientId,
            SupplierId = offer.SupplierId,
            Name = ingredientNames.GetValueOrDefault(offer.IngredientId, "Okänd råvara"),
            ArticleNumber = offer.ArticleNumber,
            PricePerKg = offer.PricePerKg,
            SupplierName = offer.SupplierId.HasValue ? supplierNames.GetValueOrDefault(offer.SupplierId.Value, "Okänd leverantör") : "Ingen leverantör"
        }).ToList();
    }

    public async Task AddAsync(string name, string articleNumber, decimal pricePerKg, int? supplierId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Råvarans namn måste anges.");
        if (string.IsNullOrWhiteSpace(articleNumber)) throw new ArgumentException("Artikelnummer måste anges.");
        ValidatePrice(pricePerKg);
        if (supplierId.HasValue && await supplierRepository.GetByIdAsync(supplierId.Value, cancellationToken) is null)
            throw new ArgumentException("Vald leverantör finns inte.");

        if (supplierId is null) throw new ArgumentException("Välj en leverantör.");
        await supplierIngredientRepository.AddWithIngredientAsync(name.Trim(), new SupplierIngredient
        {
            SupplierId = supplierId, ArticleNumber = articleNumber.Trim(), PricePerKg = pricePerKg
        }, cancellationToken);
    }

    public async Task UpdatePriceAsync(int supplierIngredientId, decimal pricePerKg, CancellationToken cancellationToken = default)
    {
        ValidatePrice(pricePerKg);
        var offer = await supplierIngredientRepository.GetByIdAsync(supplierIngredientId, cancellationToken)
            ?? throw new ArgumentException("Råvaran hittades inte.");
        offer.PricePerKg = pricePerKg;
        await supplierIngredientRepository.UpdateAsync(offer, cancellationToken);
    }

    public async Task UpdateSupplierAsync(int supplierIngredientId, int? supplierId, CancellationToken cancellationToken = default)
    {
        if (supplierId.HasValue && await supplierRepository.GetByIdAsync(supplierId.Value, cancellationToken) is null)
            throw new ArgumentException("Vald leverantör finns inte.");
        var offer = await supplierIngredientRepository.GetByIdAsync(supplierIngredientId, cancellationToken)
            ?? throw new ArgumentException("Råvaran hittades inte.");
        if (supplierId.HasValue)
        {
            var offers = await supplierIngredientRepository.GetAllAsync(cancellationToken);
            if (offers.Any(o => o.SupplierIngredientId != offer.SupplierIngredientId &&
                o.SupplierId == supplierId &&
                (o.IngredientId == offer.IngredientId || o.ArticleNumber == offer.ArticleNumber)))
            {
                throw new ArgumentException("Leverantören har redan råvaran eller artikelnumret. Välj en annan leverantör.");
            }
        }

        offer.SupplierId = supplierId;
        await supplierIngredientRepository.UpdateAsync(offer, cancellationToken);
    }

    private static void ValidatePrice(decimal price)
    {
        if (price < 0 || price > 9999999999.99m || decimal.Round(price, 2) != price)
            throw new ArgumentException("Ange ett pris som inte är negativt, med högst två decimaler.");
    }
}
