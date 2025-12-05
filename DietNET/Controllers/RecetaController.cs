using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class RecetaController : Controller
    {
        public IActionResult Receta()
        {
            return View("Receta", "Receta");
        }
    }
}
