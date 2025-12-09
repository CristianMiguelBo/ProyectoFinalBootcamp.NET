using DietNET.DAL;
using DietNET.DAL.DietNET.DAL;
using DietNET.Models;
using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class DetallesRecetaController : Controller
    {
        private readonly ILogger<DetallesRecetaController> _logger;
        private readonly DietNetContext _context;


        public DetallesRecetaController(ILogger<DetallesRecetaController> logger, DietNetContext context)
        {
            _logger = logger;
            _context = context;
        }
        public IActionResult CrearReceta()
        {
            return View("DetallesReceta", "DetallesReceta");
        }

        [HttpPost]
        public IActionResult ToggleFavorita([FromBody] FavoritaRequest request)
        {
            string email = HttpContext.Session.GetString("NombreUsuario");

            if (email == null)
                return Json(new { success = false });

            var usuarioDAL = new UsuarioDAL(_context);
            var favoritoDAL = new FavoritoDAL(_context);

            var usuario = usuarioDAL.ObtenerUsuarioPorEmail(email);
            if (usuario == null)
                return Json(new { success = false });

            bool nuevoEstado = favoritoDAL.Toggle(usuario.IdUsuario, request.idReceta);

            return Json(new { success = true, favorita = nuevoEstado });
        }

        public class FavoritaRequest
        {
            public int idReceta { get; set; }
        }
    }
}
