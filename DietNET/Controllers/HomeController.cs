using System.Diagnostics;
using DietNET.Models;
using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            string NombreCompleto = HttpContext.Session.GetString("NombreCompleto");
            if (string.IsNullOrEmpty(NombreCompleto))
            {

                return RedirectToAction("Login", "Authentication");

            }
            ViewBag.NombreCompleto = NombreCompleto;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
