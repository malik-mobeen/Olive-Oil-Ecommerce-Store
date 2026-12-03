using Microsoft.AspNetCore.Mvc;
using Store.Models;
namespace Store.Controllers;
public class ProductsController : Controller {
    public IActionResult Index() {
        var products = new List<OliveOil> {
            new OliveOil { Name = "Extra Virgin", VolumeMl = 500, Price = 1800 },
            new OliveOil { Name = "Virgin", VolumeMl = 250, Price = 950 }
        };
        return View(products);
    }
}
