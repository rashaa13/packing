using Microsoft.AspNetCore.Mvc;

namespace packing.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Patterns()
        {
            return View();
        }

        public IActionResult PrintingOptions()
        {
            return View();
        }
    }
}
