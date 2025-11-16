using SimpleInventory.Communication.Response;

namespace SimpleInventory.Application.UserCases.Products.Response.FindProduct
{
    public interface IFindProductByIdUseCase
    {
        Task<ProductResponse> Execute(int productId);
    }
}
