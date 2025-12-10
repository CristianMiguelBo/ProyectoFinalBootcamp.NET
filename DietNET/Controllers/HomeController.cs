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
            int? id = HttpContext.Session.GetInt32("IDUsuario");
            
            if (id == null)
            {

                return RedirectToAction("Login", "Authentication");

            }
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            HomeViewModel view = new HomeViewModel();
            view.listaRecetas = recetaDAL.GetAllReceta();


            return View(view);
        }
        

        [HttpGet]
        public IActionResult Buscar(string busqueda)
        {
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            HomeViewModel view = new HomeViewModel();
            ViewBag.Busqueda = busqueda; // <-- AQUÍ GUARDAMOS EL TEXTO BUSCADO


            if (!string.IsNullOrEmpty(busqueda))
            {
            view.listaRecetas = recetaDAL.GetRecetaByName(busqueda);

            return View("Index",view);

            }
            else
            {
                view.listaRecetas = recetaDAL.GetAllReceta();

                return View("Index", view);
            }
        }

        [HttpGet]
        public ActionResult Recetas(string busqueda, int[] categorias)
        {
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            HomeViewModel view = new HomeViewModel();
            view.listaRecetas = recetaDAL.GetRecetasFiltradas(busqueda, categorias);


            ViewBag.CategoriasSeleccionadas = categorias ?? Array.Empty<int>();
            ViewBag.Busqueda = busqueda;

            return View("Index",view);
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
