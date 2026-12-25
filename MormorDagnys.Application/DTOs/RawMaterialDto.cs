namespace MormorDagnys.Application.DTOs;

public sealed class RawMaterialDto
{
    public int SupplierIngredientId { get; init; }
    public int IngredientId { get; init; }
    public int? SupplierId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string ArticleNumber { get; init; } = string.Empty;
    public decimal PricePerKg { get; init; }
    public string SupplierName { get; init; } = "Ingen leverantör";
    public override string ToString() => $"{Name} · {ArticleNumber}\n{PricePerKg:0.00} kr/kg · {SupplierName}";
}
