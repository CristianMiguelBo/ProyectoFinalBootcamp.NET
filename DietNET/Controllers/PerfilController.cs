using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class PerfilController : Controller
    {
        public IActionResult Cuenta()
        {
            return View();
        }

        public IActionResult CrearReceta()
        {
            return RedirectToAction("CrearReceta", "Receta");
        }
    }
}
