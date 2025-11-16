using SimpleInventory.Domain.Entities;
using SimpleInventory.Domain.Interfaces;


namespace SimpleInventory.Application.UserCases.Products.Request.Delete;

public class DeleteProductUseCase : IDeleteProductUseCase
{
    private readonly IRepository<Product> repository;

    public DeleteProductUseCase(IRepository<Product> repository)
    {
        this.repository = repository;
    }
    public async Task<bool> ExecuteAsync(int id, string imagePath)
    {
        var product = await repository.GetByIdAsync(id);
        if (product == null) return false;
        repository.Delete(product);

        // Deleta a imagem antiga se não for a padrão
        var oldFileName = Path.GetFileName(product.PhotoPath);
        if (!string.Equals(oldFileName, "NoImagemAvailable.png", StringComparison.OrdinalIgnoreCase))
        {
            var oldFullPath = Path.Combine(imagePath, oldFileName);
            if (File.Exists(oldFullPath))
                File.Delete(oldFullPath);
        }
        await repository.SaveChangesAsync();
        return true;
    }
}
