using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Diagnostics;
using DietNET.Models.ViewModels;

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
            string username = HttpContext.Session.GetString("NombreUsuario");
            if (string.IsNullOrEmpty(username))
            {

                return RedirectToAction("Login", "Authentication");

            }
            ViewBag.Username = username;
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            HomeViewModel view = new HomeViewModel();
            view.listaRecetas = recetaDAL.GetAllReceta();


            return View(view);
        }



        [HttpPost]
        public IActionResult Buscar(string busqueda)
        {
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            HomeViewModel view = new HomeViewModel();

            if (!string.IsNullOrEmpty(busqueda))
                view.listaRecetas = recetaDAL.GetRecetaByName(busqueda);

            return View("Index",view);
        }



        [HttpPost]

        public ActionResult Recetas(string busqueda, int[] categorias)
        {
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            HomeViewModel view = new HomeViewModel();
            view.listaRecetas = recetaDAL.GetRecetasFiltradas(busqueda, categorias);


            ViewBag.CategoriasSeleccionadas = categorias ?? Array.Empty<int>();
            ViewBag.Busqueda = busqueda;

            return View("Index", view);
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
