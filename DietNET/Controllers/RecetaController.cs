using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class RecetaController : Controller
    {
        public IActionResult CrearReceta()
        {
            return View();
        }

        public IActionResult Receta()
        {
            return View();
        }
    }
}
