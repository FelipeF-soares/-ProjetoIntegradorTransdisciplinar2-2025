using MapsterMapper;
using SimpleInventory.Communication.Response;
using SimpleInventory.Domain.Entities;
using SimpleInventory.Domain.Interfaces;

namespace SimpleInventory.Application.UserCases.Products.Request.Update;

public class UpdateProductUseCase : IUpdateProductUseCase
{
    private readonly IRepository<Product> repository;
    private readonly IMapper mapping;

    public UpdateProductUseCase(IRepository<Product> repository,IMapper mapping)
    {
        this.repository = repository;
        this.mapping = mapping;
    }
    public async Task ExecuteAsync(ProductUpdate request, string imagePath)
    {
        // Busca o produto existente
        var existingProduct = await repository.GetByIdAsync(request.Id);

        // Verifica se foi enviada uma nova imagem
        if (request.Photo == null || request.Photo.Length == 0)
        {
            // Mantém a imagem atual
            request.PhotoPath = existingProduct.PhotoPath;
        }
        else
        {
            // Cria o diretório se não existir
            if (!Directory.Exists(imagePath))
                Directory.CreateDirectory(imagePath);

            // Deleta a imagem antiga se não for a padrão
            var oldFileName = Path.GetFileName(existingProduct.PhotoPath);
            if (!string.Equals(oldFileName, "NoImagemAvailable.png", StringComparison.OrdinalIgnoreCase))
            {
                var oldFullPath = Path.Combine(imagePath, oldFileName);
                if (File.Exists(oldFullPath))
                    File.Delete(oldFullPath);
            }

            // Cria o novo arquivo de imagem
            var newFileName = $"{Guid.NewGuid()}{Path.GetExtension(request.Photo.FileName)}";
            var newFullPath = Path.Combine(imagePath, newFileName);

            using (var stream = new FileStream(newFullPath, FileMode.Create))
            {
                await request.Photo.CopyToAsync(stream);
            }

            // Define o novo caminho relativo
            request.PhotoPath = Path.Combine("/images", newFileName).Replace("\\", "/");
            
        }
        // Atualiza o produto com os novos dados
        existingProduct.Name = request.Name;
        existingProduct.PhotoPath = request.PhotoPath;
        existingProduct.Price = request.Price;
        existingProduct.Quantity = request.Quantity;
        existingProduct.Description = request.Description;

        await repository.SaveChangesAsync();

    }
}
