using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class PerfilController : Controller
    {
        private readonly ILogger<PerfilController> _logger;
        private readonly DietNetContext _context;


        public PerfilController(ILogger<PerfilController> logger, DietNetContext context)
        {
            _logger = logger;
            _context = context;
        }
        public IActionResult Cuenta()
        {
            string emailUsuario = HttpContext.Session.GetString("EmailUsuario");
            UsuarioDAL dal = new UsuarioDAL(_context);
            Usuario usuario = dal.ObtenerUsuarioPorEmail(emailUsuario);
            RecetaDAL recetaDAL = new RecetaDAL(_context);  
            FavoritoDAL favoritoDal = new FavoritoDAL(_context);
            PerfilViewModel viewModel = new PerfilViewModel();
            viewModel.usuarioActivo = usuario;
            viewModel.TotalRecetas = usuario.Receta.Count;
            viewModel.TotalFavoritas = usuario.UsuarioRecetaFavorita.Count;
            viewModel.TotalMeGusta = favoritoDal.GetTotalMeGustaRecibidos(usuario.IdUsuario);
            viewModel.RecetasUsuario = recetaDAL.RecetasByUserID(usuario.IdUsuario);
            viewModel.RecetasFavoritas = favoritoDal.GetFavoritasByUsuario(usuario.IdUsuario);
            return View(viewModel);
        }

        public IActionResult CrearReceta()
        {
            return RedirectToAction("CrearReceta", "Receta");
        }
        public IActionResult EditarPerfil()
        {
            return View();
        }
    }
}
