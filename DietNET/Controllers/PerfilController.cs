using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.ViewModels;
using DietNET.Tools;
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
            int? id = HttpContext.Session.GetInt32("IDUsuario");
            if (id == null)
                return RedirectToAction("Login", "Authentication");

            UsuarioDAL dal = new UsuarioDAL(_context);
            Usuario usuario = dal.GetUsuarioById(id);

            RecetaDAL recetaDAL = new RecetaDAL(_context);
            FavoritoDAL favoritoDal = new FavoritoDAL(_context);

            PerfilViewModel viewModel = new PerfilViewModel
            {
                usuarioActivo = usuario,
                TotalRecetas = usuario.Receta.Count,
                TotalFavoritas = usuario.UsuarioRecetaFavorita.Count,
                TotalMeGusta = favoritoDal.GetTotalMeGustaRecibidos(usuario.IdUsuario),
                RecetasUsuario = recetaDAL.RecetasByUserID(usuario.IdUsuario),
                RecetasFavoritas = favoritoDal.GetFavoritasByUsuario(usuario.IdUsuario)
            };

            return View(viewModel);
        }

        public IActionResult CrearReceta()
        {
            return RedirectToAction("CrearReceta", "Receta");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarReceta(int IdReceta)
        {
            if (HttpContext.Session.GetInt32("IDUsuario") == null)
                return RedirectToAction("Login", "Authentication");

            return RedirectToAction("EliminarReceta", "Receta", new { IdReceta });
        }

        [HttpGet]
        public IActionResult EditarPerfil()
        {
            int? id = HttpContext.Session.GetInt32("IDUsuario");
            if (id == null)
                return RedirectToAction("Login", "Authentication");

            UsuarioDAL dal = new UsuarioDAL(_context);
            Usuario usuario = dal.GetUsuarioById(id);

            var viewModel = new EditarPerfilViewModel
            {
                NombreUsuario = usuario.NombreUsuario,
                EmailUsuario = usuario.EmailUsuario,
                DescripcionUsuario = usuario.DescripcionUsuario,
                FotoPerfilActual = usuario.FotoPerfil
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarPerfil(EditarPerfilViewModel model)
        {
            int? id = HttpContext.Session.GetInt32("IDUsuario");
            if (id == null)
                return RedirectToAction("Login", "Authentication");

            UsuarioDAL dal = new UsuarioDAL(_context);
            Usuario usuario = dal.GetUsuarioById(id);

            if (!ModelState.IsValid)
            {
                model.FotoPerfilActual = usuario.FotoPerfil;
                return View(model);
            }

            if (usuario.EmailUsuario != model.EmailUsuario &&
                dal.ExisteEmail(model.EmailUsuario))
            {
                ModelState.AddModelError(nameof(model.EmailUsuario),
                    "Ya existe un usuario con este correo");
                model.FotoPerfilActual = usuario.FotoPerfil;
                return View(model);
            }

            usuario.NombreUsuario = model.NombreUsuario;
            usuario.EmailUsuario = model.EmailUsuario;
            usuario.DescripcionUsuario = model.DescripcionUsuario;

            if (model.FotoPerfil != null && model.FotoPerfil.Length > 0)
            {
                if (!string.IsNullOrEmpty(usuario.FotoPerfil))
                {
                    string ruta = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        usuario.FotoPerfil.Replace("~/", "")
                    );

                    if (System.IO.File.Exists(ruta))
                        System.IO.File.Delete(ruta);
                }

                usuario.FotoPerfil = await FilesHelper.UploadImage(
                    model.FotoPerfil,
                    ImageFolder.Usuario
                );
            }

            dal.ActualizarUsuario(usuario);

            if (!string.IsNullOrWhiteSpace(model.Password))
                dal.EditarContra(usuario, model.Password);

            HttpContext.Session.SetString("NombreUsuario", usuario.NombreUsuario);
            HttpContext.Session.SetString("EmailUsuario", usuario.EmailUsuario);

            return RedirectToAction("Cuenta", "Perfil");
        }
    }
}


