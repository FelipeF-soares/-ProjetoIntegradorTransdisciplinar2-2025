using SimpleInventory.Communication.Request;

namespace SimpleInventory.Application.UserCases.Products.Request.Create;

public interface ICreateProductUseCase
{
    Task ExecuteAsync(ProductRequest request, string imagePath);
}
