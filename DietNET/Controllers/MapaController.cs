using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class MapaController : Controller
    {
        public IActionResult MapaSupermercados()
        {
            return View();
        }
    }
}
