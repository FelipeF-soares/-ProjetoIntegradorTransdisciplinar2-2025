using SimpleInventory.Domain.Entities;

namespace SimpleInventory.Application.UserCases.Products.Request.Delete;

public interface IDeleteProductUseCase
{
    Task<bool> ExecuteAsync(int id, string imagePath);
}
