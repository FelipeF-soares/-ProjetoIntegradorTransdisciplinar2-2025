using MapsterMapper;
using SimpleInventory.Communication.Response;
using SimpleInventory.Domain.Entities;
using SimpleInventory.Domain.Interfaces;

namespace SimpleInventory.Application.UserCases.Products.Response.ListProducts;

public class ListAllProductUserCase : IListAllProductUserCase
{
    private readonly IRepository<Product> repository;
    private readonly IMapper mapper;

    public ListAllProductUserCase(IRepository<Product> repository, IMapper mapper)
    {
        this.repository = repository;
        this.mapper = mapper;
    }

    public async Task<List<ProductResponse>> Execute()
    {
        var products = await repository.GetAllAsync();
        var productResponse = mapper.Map<IEnumerable<ProductResponse>>(products);
        return productResponse.ToList();
    }
}
