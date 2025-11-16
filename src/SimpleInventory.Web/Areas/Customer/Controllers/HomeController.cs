using Microsoft.AspNetCore.Mvc;
using SimpleInventory.Application.UserCases.Products.Response.ListProducts;

namespace SimpleInventory.Web.Areas.Customer.Controllers;

[Area("Customer")]
public class HomeController : Controller
{
    private readonly IListAllProductUserCase allProducts;

    public HomeController(IListAllProductUserCase allProducts)
    {
        this.allProducts = allProducts;
    }

    public async Task<IActionResult> Index()
    {
        var products = await allProducts.Execute();
        return View(products);
    }
}
