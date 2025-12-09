using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class RecetaController : Controller
    {
        [HttpGet]
        public IActionResult CrearReceta()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Receta()
        {
            return View();
        }
    }
}
