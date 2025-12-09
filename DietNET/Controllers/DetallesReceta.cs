using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class DetallesReceta : Controller
    {
        public IActionResult Receta()
        {
            return View("DetallesReceta", "DetallesReceta");
        }
    }
}
