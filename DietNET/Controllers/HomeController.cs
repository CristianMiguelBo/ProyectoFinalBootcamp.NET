using DietNET.DAL;
using DietNET.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
            List<Receta> listaRecetas = recetaDAL.GetAllReceta();


            return View(listaRecetas);
        }

        [HttpGet]
        public IActionResult Buscar(string busqueda)

        {
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            List<Receta> listaRecetas = recetaDAL.GetRecetaByName(busqueda);


            // Devuelve la misma vista Index
            return View("Index", listaRecetas);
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
