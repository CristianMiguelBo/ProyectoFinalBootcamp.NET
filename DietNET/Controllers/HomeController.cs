using System.Diagnostics;
using DietNET.DAL;
using DietNET.Models;
using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DietNetContext _context;


        public HomeController(ILogger<HomeController> logger, DietNetContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            /* string username = HttpContext.Session.GetString("Username");
             if (string.IsNullOrEmpty(username))
             {

                 return RedirectToAction("Login", "Authentication");

             }
             ViewBag.Username = username;*/

            UsuarioDAL dal = new UsuarioDAL(_context);

            dal.GetAllUsuarios();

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
