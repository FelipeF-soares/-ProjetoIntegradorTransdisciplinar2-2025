using Mapster;
using SimpleInventory.Communication.Response;
using SimpleInventory.Communication.Request;
using SimpleInventory.Domain.Entities;

namespace SimpleInventory.Application.Common.Mappings;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<IEnumerable<Product>, IEnumerable<ProductResponse>>();
        config.NewConfig<ProductRequest, Product>().Ignore(dest => dest.PhotoPath);
        config.NewConfig<ProductResponse,ProductUpdate>().Ignore(dest => dest.Photo);
        config.NewConfig<ProductUpdate, Product>();
    }
}
