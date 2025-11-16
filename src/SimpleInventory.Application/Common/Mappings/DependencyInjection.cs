using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using SimpleInventory.Application.UserCases.Products.Request.Create;
using SimpleInventory.Application.UserCases.Products.Request.Delete;
using SimpleInventory.Application.UserCases.Products.Request.Update;
using SimpleInventory.Application.UserCases.Products.Response.FindProduct;
using SimpleInventory.Application.UserCases.Products.Response.ListProducts;
using System.Reflection;

namespace SimpleInventory.Application.Common.Mappings;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Configuração do Mapster
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(Assembly.GetExecutingAssembly());

        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();
        // ListAllProduct
        services.AddScoped<IListAllProductUserCase, ListAllProductUserCase>();
        // AddProduct
        services.AddScoped<ICreateProductUseCase, CreateProductUseCase>();
        // Update
        services.AddTransient<IUpdateProductUseCase, UpdateProductUseCase>();
        // Delete
        services.AddTransient<IDeleteProductUseCase, DeleteProductUseCase>();
        //FindByID
        services.AddScoped<IFindProductByIdUseCase, FindProductByIdUseCase>();
        return services;
    }
}
