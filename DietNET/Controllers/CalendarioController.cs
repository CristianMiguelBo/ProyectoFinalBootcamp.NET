using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class CalendarioController : Controller
    {
        public IActionResult PlanSemanal()
        {
            return View();
        }
    }
}
