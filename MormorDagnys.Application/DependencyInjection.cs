using Microsoft.Extensions.DependencyInjection;
using MormorDagnys.Application.Interfaces;
using MormorDagnys.Application.Services;

namespace MormorDagnys.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IRawMaterialService, RawMaterialService>();
        return services;
    }
}
