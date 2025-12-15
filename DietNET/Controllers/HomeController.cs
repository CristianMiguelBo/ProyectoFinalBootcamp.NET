using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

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
            if (HttpContext.Session.GetInt32("IDUsuario") == null)
                return RedirectToAction("Login", "Authentication");

            RecetaDAL recetaDAL = new RecetaDAL(_context);

            HomeViewModel view = new HomeViewModel
            {
                listaRecetas = recetaDAL.GetAllReceta()
            };

            return View(view);
        }

        [HttpGet]
        public IActionResult Buscar(string busqueda)
        {
            if (HttpContext.Session.GetInt32("IDUsuario") == null)
                return RedirectToAction("Login", "Authentication");

            RecetaDAL recetaDAL = new RecetaDAL(_context);

            HomeViewModel view = new HomeViewModel
            {
                listaRecetas = string.IsNullOrWhiteSpace(busqueda)
                    ? recetaDAL.GetAllReceta()
                    : recetaDAL.GetRecetaByName(busqueda)
            };

            ViewBag.Busqueda = busqueda;

            return View("Index", view);
        }

        [HttpGet]
        public IActionResult Recetas(string busqueda, int[] categorias)
        {
            if (HttpContext.Session.GetInt32("IDUsuario") == null)
                return RedirectToAction("Login", "Authentication");

            RecetaDAL recetaDAL = new RecetaDAL(_context);

            HomeViewModel view = new HomeViewModel
            {
                listaRecetas = recetaDAL.GetRecetasFiltradas(busqueda, categorias)
            };

            ViewBag.Busqueda = busqueda;
            ViewBag.CategoriasSeleccionadas = categorias ?? Array.Empty<int>();

            return View("Index", view);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
