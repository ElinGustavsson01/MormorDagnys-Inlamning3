using MormorDagnys.Domain.Entities;
using MormorDagnys.Domain.Interfaces;
using Npgsql;
using NpgsqlTypes;

namespace MormorDagnys.Infrastructure.Repositories;

public sealed class SupplierIngredientRepository(NpgsqlDataSource dataSource) : ISupplierIngredientRepository
{
    public async Task<IReadOnlyList<SupplierIngredient>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = new List<SupplierIngredient>();
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("SELECT supplier_ingredient_id, supplier_id, ingredient_id, article_number, price_per_kg FROM supplier_ingredients ORDER BY supplier_ingredient_id;", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) items.Add(Map(reader));
        return items;
    }

    public async Task<SupplierIngredient?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("SELECT supplier_ingredient_id, supplier_id, ingredient_id, article_number, price_per_kg FROM supplier_ingredients WHERE supplier_ingredient_id=@id;", connection);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    public async Task<int> AddAsync(SupplierIngredient entity, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("INSERT INTO supplier_ingredients(supplier_id, ingredient_id, article_number, price_per_kg) VALUES(@supplier, @ingredient, @article, @price) RETURNING supplier_ingredient_id;", connection);
        command.Parameters.AddWithValue("supplier", NpgsqlDbType.Integer, (object?)entity.SupplierId ?? DBNull.Value);
        command.Parameters.AddWithValue("ingredient", entity.IngredientId); command.Parameters.AddWithValue("article", entity.ArticleNumber); command.Parameters.AddWithValue("price", entity.PricePerKg);
        return (int)(await command.ExecuteScalarAsync(cancellationToken) ?? throw new InvalidOperationException("Råvaruleverantören kunde inte sparas."));
    }

    public async Task<int> AddWithIngredientAsync(string ingredientName, SupplierIngredient entity, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        // En SQL-sats: om pris/leverantör/artikelnummer är ogiltigt, sparas inte heller råvaran.
        await using var command = new NpgsqlCommand("""
            WITH ingredient AS (
                INSERT INTO ingredients(name) VALUES(@name)
                ON CONFLICT(name) DO UPDATE SET name=EXCLUDED.name
                RETURNING ingredient_id
            )
            INSERT INTO supplier_ingredients(supplier_id, ingredient_id, article_number, price_per_kg)
            SELECT @supplier, ingredient_id, @article, @price FROM ingredient
            RETURNING supplier_ingredient_id;
            """, connection);
        command.Parameters.AddWithValue("name", ingredientName);
        command.Parameters.AddWithValue("supplier", NpgsqlDbType.Integer, (object?)entity.SupplierId ?? DBNull.Value);
        command.Parameters.AddWithValue("article", entity.ArticleNumber);
        command.Parameters.AddWithValue("price", entity.PricePerKg);
        return (int)(await command.ExecuteScalarAsync(cancellationToken)
            ?? throw new InvalidOperationException("Råvaran kunde inte sparas."));
    }

    public async Task UpdateAsync(SupplierIngredient entity, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("UPDATE supplier_ingredients SET supplier_id=@supplier, ingredient_id=@ingredient, article_number=@article, price_per_kg=@price WHERE supplier_ingredient_id=@id;", connection);
        command.Parameters.AddWithValue("supplier", NpgsqlDbType.Integer, (object?)entity.SupplierId ?? DBNull.Value); command.Parameters.AddWithValue("ingredient", entity.IngredientId);
        command.Parameters.AddWithValue("article", entity.ArticleNumber); command.Parameters.AddWithValue("price", entity.PricePerKg); command.Parameters.AddWithValue("id", entity.SupplierIngredientId);
        if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
            throw new InvalidOperationException("Råvaran finns inte längre.");
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("DELETE FROM supplier_ingredients WHERE supplier_ingredient_id=@id;", connection);
        command.Parameters.AddWithValue("id", id); await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static SupplierIngredient Map(NpgsqlDataReader reader) => new()
    {
        SupplierIngredientId = reader.GetInt32(0), SupplierId = reader.IsDBNull(1) ? null : reader.GetInt32(1),
        IngredientId = reader.GetInt32(2), ArticleNumber = reader.GetString(3), PricePerKg = reader.GetDecimal(4)
    };
}
