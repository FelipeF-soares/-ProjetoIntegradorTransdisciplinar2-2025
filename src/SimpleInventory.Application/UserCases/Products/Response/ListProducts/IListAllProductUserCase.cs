using SimpleInventory.Communication.Response;

namespace SimpleInventory.Application.UserCases.Products.Response.ListProducts;

public interface IListAllProductUserCase
{
    Task<List<ProductResponse>> Execute();
}
