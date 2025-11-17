using Microsoft.AspNetCore.Mvc;
using packing.Models;
using System.Diagnostics;

namespace packing.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Home Page
        public IActionResult Index()
        {
            return View();
        }

        // About Us Page
        public IActionResult About()
        {
            return View();
        }

        // Products Page
        public IActionResult Products()
        {
            return View();
        }


        // Factory Page
        public IActionResult Factory()
        {
            return View();
        }

       

        // Careers Page
        public IActionResult Careers()
        {
            return View();
        }

        // Apply Page
        public IActionResult Apply()
        {
            return View();
        }



        // Contact Page
        public IActionResult Contact()
        {
            return View();
        }

        // Industrial Packaging Page
        public IActionResult IndustrialPackaging()
        {
            return View();
        }

        // Food Packaging Page
        public IActionResult FoodPackaging()
        {
            return View();
        }

        // Privacy Page (default)
        public IActionResult Privacy()
        {
            return View();
        }

        // Error Page
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
