using Mapster;
using Microsoft.AspNetCore.Mvc;
using SimpleInventory.Application.UserCases.Products.Request.Create;
using SimpleInventory.Application.UserCases.Products.Request.Delete;
using SimpleInventory.Application.UserCases.Products.Request.Update;
using SimpleInventory.Application.UserCases.Products.Response.FindProduct;
using SimpleInventory.Application.UserCases.Products.Response.ListProducts;
using SimpleInventory.Communication.Request;
using SimpleInventory.Communication.Response;
using SimpleInventory.Domain.Entities;

namespace SimpleInventory.Web.Areas.Admin.Controllers;
[Area("Admin")]
public class ProductController : Controller
{
    private readonly IListAllProductUserCase listAll;
    private readonly ICreateProductUseCase createProduct;
    private readonly IWebHostEnvironment env;
    private readonly IFindProductByIdUseCase findProduct;
    private readonly IUpdateProductUseCase updateProduct;
    private readonly IDeleteProductUseCase deleteProduct;

    public ProductController(
        IListAllProductUserCase listAll, 
        ICreateProductUseCase createProduct, 
        IWebHostEnvironment env,
        IFindProductByIdUseCase findProduct,
        IUpdateProductUseCase updateProduct,
        IDeleteProductUseCase deleteProduct
        )
    {
        this.listAll = listAll;
        this.createProduct = createProduct;
        this.env = env;
        this.findProduct = findProduct;
        this.updateProduct = updateProduct;
        this.deleteProduct = deleteProduct;
    }
    
    public async Task<IActionResult> Index()
    {
        var responseProduct = await listAll.Execute();
        return View(responseProduct);
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductRequest model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var imagePath = Path.Combine(env.WebRootPath, "images");
        await createProduct.ExecuteAsync(model, imagePath);
        TempData["success"] = "Produto Criado Com Sucesso"; 
        return RedirectToAction("Index");
    }
    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var response = await findProduct.Execute(id);
        var update = response.Adapt<ProductUpdate>();
        return View(update);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(ProductUpdate model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var imagePath = Path.Combine(env.WebRootPath, "images");
        await updateProduct.ExecuteAsync(model, imagePath);
        TempData["success"] = "Produto Atualizado Com Sucesso";
        return RedirectToAction("Update", new {id = model.Id});
    }
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var imagePath = Path.Combine(env.WebRootPath, "images");
        var deleted = await deleteProduct.ExecuteAsync(id, imagePath);
        TempData["success"] = "Produto Excluído Com Sucesso";
        return RedirectToAction("Index");
    }
}
