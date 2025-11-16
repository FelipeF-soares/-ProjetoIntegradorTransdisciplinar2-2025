using MapsterMapper;
using SimpleInventory.Communication.Response;
using SimpleInventory.Domain.Entities;
using SimpleInventory.Domain.Interfaces;

namespace SimpleInventory.Application.UserCases.Products.Response.FindProduct;

public class FindProductByIdUseCase : IFindProductByIdUseCase
{
    private readonly IRepository<Product> repository;
    private readonly IMapper mapper;

    public FindProductByIdUseCase(IRepository<Product> repository, IMapper mapper)
    {
        this.repository = repository;
        this.mapper = mapper;
    }
    public async Task<ProductResponse?> Execute(int productId)
    {
       var product = await repository.GetByIdAsync(productId);
       var productResponse = mapper.Map<ProductResponse>(product);
        return productResponse;
    }
}
