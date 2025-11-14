using CLDV6212POE.SharedStorage;
using CLDV6212POE.SharedStorage.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLDV6212POE.PART1.WebApp.Controllers;

public class HomeController : Controller
{
    private readonly AzureStorageService _service;
    public HomeController(AzureStorageService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _service.GetCustomersAsync();
        var products = await _service.GetProductsAsync();
        var orders = await _service.GetOrdersAsync();
        var files = await _service.ListFilesInShareAsync();

        ViewData["Customers"] = customers;
        ViewData["Products"] = products;
        ViewData["Orders"] = orders;
        ViewData["Files"] = files;

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Initialize()
    {
        var customers = (await _service.GetCustomersAsync()).ToList();
        var products = (await _service.GetProductsAsync()).ToList();
        if(!customers.Any())
        {
            await _service.AddCustomerAsync(new Customer{ Id = Guid.NewGuid().ToString(), Name = "John Doe", Email = "john@example.com", Phone = "+2712345678" });
            await _service.AddCustomerAsync(new Customer{ Id = Guid.NewGuid().ToString(), Name = "Jane Smith", Email = "jane@example.com", Phone = "+27111222333" });
        }
        if(!products.Any())
        {
            await _service.AddProductAsync(new Product{ Id = Guid.NewGuid().ToString(), Name = "Running Shoes", Description = "Comfortable running shoes.", Price = 999.99M });
            await _service.AddProductAsync(new Product{ Id = Guid.NewGuid().ToString(), Name = "Soccer Ball", Description = "Standard size 5 soccer ball.", Price = 199.50M });
        }
        return RedirectToAction(nameof(Index));
    }
}
