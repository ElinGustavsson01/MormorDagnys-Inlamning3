using MormorDagnys.Domain.Entities;
using MormorDagnys.Domain.Interfaces;
using Npgsql;

namespace MormorDagnys.Infrastructure.Repositories;

public sealed class IngredientRepository(NpgsqlDataSource dataSource) : IGenericRepository<Ingredient>
{
    public async Task<IReadOnlyList<Ingredient>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = new List<Ingredient>();
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("SELECT ingredient_id, name FROM ingredients ORDER BY name;", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) items.Add(new Ingredient { IngredientId = reader.GetInt32(0), Name = reader.GetString(1) });
        return items;
    }

    public async Task<Ingredient?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("SELECT ingredient_id, name FROM ingredients WHERE ingredient_id=@id;", connection);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? new Ingredient { IngredientId = reader.GetInt32(0), Name = reader.GetString(1) } : null;
    }

    public async Task<int> AddAsync(Ingredient entity, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("INSERT INTO ingredients(name) VALUES(@name) ON CONFLICT(name) DO UPDATE SET name=EXCLUDED.name RETURNING ingredient_id;", connection);
        command.Parameters.AddWithValue("name", entity.Name);
        return (int)(await command.ExecuteScalarAsync(cancellationToken) ?? throw new InvalidOperationException("Råvaran kunde inte sparas."));
    }

    public async Task UpdateAsync(Ingredient entity, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("UPDATE ingredients SET name=@name WHERE ingredient_id=@id;", connection);
        command.Parameters.AddWithValue("name", entity.Name); command.Parameters.AddWithValue("id", entity.IngredientId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("DELETE FROM ingredients WHERE ingredient_id=@id;", connection);
        command.Parameters.AddWithValue("id", id); await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
