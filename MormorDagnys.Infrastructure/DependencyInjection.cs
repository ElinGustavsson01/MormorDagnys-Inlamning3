using Microsoft.Extensions.DependencyInjection;
using MormorDagnys.Domain.Entities;
using MormorDagnys.Domain.Interfaces;
using MormorDagnys.Infrastructure.Repositories;
using Npgsql;

namespace MormorDagnys.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton<NpgsqlDataSource>(_ => NpgsqlDataSource.Create(connectionString));
        services.AddScoped<IGenericRepository<Supplier>, SupplierRepository>();
        services.AddScoped<IGenericRepository<Ingredient>, IngredientRepository>();
        services.AddScoped<ISupplierIngredientRepository, SupplierIngredientRepository>();
        services.AddScoped<IGenericRepository<SupplierIngredient>>(provider => provider.GetRequiredService<ISupplierIngredientRepository>());
        return services;
    }
}
