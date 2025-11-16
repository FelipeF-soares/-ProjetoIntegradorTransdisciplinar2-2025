using Mapster;
using SimpleInventory.Communication.Request;
using SimpleInventory.Domain.Entities;
using SimpleInventory.Domain.Interfaces;

namespace SimpleInventory.Application.UserCases.Products.Request.Create;

public class CreateProductUseCase : ICreateProductUseCase
{
    private readonly IRepository<Product> repository;

    public CreateProductUseCase(IRepository<Product> repository)
    {
        this.repository = repository;
    }
    public async Task ExecuteAsync(ProductRequest request, string imagePath)
    {
        string fileName = string.Empty;
        // Garante que o diretório existe
        if (!Directory.Exists(imagePath))
            Directory.CreateDirectory(imagePath);
        // Imagem default
        if(request.Photo == null)
        {
            fileName = "NoImagemAvailable.png";
        }
        else
        {
            // Nome único da imagem
            fileName = $"{Guid.NewGuid()}{Path.GetExtension(request.Photo.FileName)}";
            var fullPath = Path.Combine(imagePath, fileName);
            // Salva o arquivo
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await request.Photo.CopyToAsync(stream);
            }
        }
        // Caminho relativo para armazenar no banco
        var relativePath = Path.Combine("/images", fileName).Replace("\\", "/");

        var product = request.Adapt<Product>();
        product.PhotoPath = relativePath;

        await repository.AddAsync(product);
        await repository.SaveChangesAsync();
    }
}
