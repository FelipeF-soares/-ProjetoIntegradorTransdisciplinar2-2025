using SimpleInventory.Communication.Response;

namespace SimpleInventory.Application.UserCases.Products.Request.Update;

public interface IUpdateProductUseCase
{
    Task ExecuteAsync(ProductUpdate request, string imagePath);
}
