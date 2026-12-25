namespace MormorDagnys.Domain.Entities;

public sealed class SupplierIngredient
{
    public int SupplierIngredientId { get; set; }
    public int? SupplierId { get; set; }
    public int IngredientId { get; set; }
    public string ArticleNumber { get; set; } = string.Empty;
    public decimal PricePerKg { get; set; }
}
