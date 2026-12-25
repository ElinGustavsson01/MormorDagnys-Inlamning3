using MormorDagnys.Domain.Entities;
using MormorDagnys.Domain.Interfaces;
using Npgsql;

namespace MormorDagnys.Infrastructure.Repositories;

public sealed class SupplierRepository(NpgsqlDataSource dataSource) : IGenericRepository<Supplier>
{
    private const string SelectSql = """
        SELECT s.supplier_id, s.name, s.contact_person, s.phone, s.email,
               a.address_id, a.street, a.postal_code, a.city
        FROM suppliers s
        LEFT JOIN addresses a ON a.supplier_id = s.supplier_id
        """;

    public async Task<IReadOnlyList<Supplier>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = new List<Supplier>();
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(SelectSql + " ORDER BY s.name;", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) result.Add(Map(reader));
        return result;
    }

    public async Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(SelectSql + " WHERE s.supplier_id = @id;", connection);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    public async Task<int> AddAsync(Supplier entity, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            INSERT INTO suppliers(name, contact_person, phone, email)
            VALUES (@name, @contact, @phone, @email) RETURNING supplier_id;
            """, connection, transaction);
        AddSupplierParameters(command, entity);
        var id = (int)(await command.ExecuteScalarAsync(cancellationToken) ?? throw new InvalidOperationException("Leverantören kunde inte skapas."));
        await SaveAddressAsync(connection, transaction, id, entity.Address, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return id;
    }

    public async Task UpdateAsync(Supplier entity, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            UPDATE suppliers SET name=@name, contact_person=@contact, phone=@phone, email=@email
            WHERE supplier_id=@id;
            """, connection, transaction);
        AddSupplierParameters(command, entity);
        command.Parameters.AddWithValue("id", entity.SupplierId);
        await command.ExecuteNonQueryAsync(cancellationToken);
        await SaveAddressAsync(connection, transaction, entity.SupplierId, entity.Address, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("DELETE FROM suppliers WHERE supplier_id=@id;", connection);
        command.Parameters.AddWithValue("id", id);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static Supplier Map(NpgsqlDataReader reader)
    {
        var supplier = new Supplier
        {
            SupplierId = reader.GetInt32(0), Name = reader.GetString(1),
            ContactPerson = reader.GetString(2), Phone = reader.GetString(3), Email = reader.GetString(4)
        };
        if (!reader.IsDBNull(5)) supplier.Address = new Address
        {
            AddressId = reader.GetInt32(5), SupplierId = supplier.SupplierId,
            Street = reader.GetString(6), PostalCode = reader.GetString(7), City = reader.GetString(8)
        };
        return supplier;
    }

    private static void AddSupplierParameters(NpgsqlCommand command, Supplier entity)
    {
        command.Parameters.AddWithValue("name", entity.Name);
        command.Parameters.AddWithValue("contact", entity.ContactPerson);
        command.Parameters.AddWithValue("phone", entity.Phone);
        command.Parameters.AddWithValue("email", entity.Email);
    }

    private static async Task SaveAddressAsync(NpgsqlConnection connection, NpgsqlTransaction transaction, int supplierId, Address? address, CancellationToken cancellationToken)
    {
        if (address is null) return;
        await using var command = new NpgsqlCommand("""
            INSERT INTO addresses(supplier_id, street, postal_code, city)
            VALUES (@supplier, @street, @postal, @city)
            ON CONFLICT (supplier_id) DO UPDATE SET
                street=EXCLUDED.street, postal_code=EXCLUDED.postal_code, city=EXCLUDED.city;
            """, connection, transaction);
        command.Parameters.AddWithValue("supplier", supplierId);
        command.Parameters.AddWithValue("street", address.Street);
        command.Parameters.AddWithValue("postal", address.PostalCode);
        command.Parameters.AddWithValue("city", address.City);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
