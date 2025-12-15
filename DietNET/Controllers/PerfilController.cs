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
            UsuarioDAL dal = new UsuarioDAL(_context);
            Usuario usuario = dal.GetUsuarioById(id);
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

        [HttpPost]
        public IActionResult EliminarReceta(int IdReceta)
        {
            return RedirectToAction("EliminarReceta","Receta", new { IdReceta });
        }

        [HttpGet]
        public IActionResult EditarPerfil()
        {
            int? id = HttpContext.Session.GetInt32("IDUsuario");
            UsuarioDAL dal = new UsuarioDAL(_context);
            Usuario usuario = dal.GetUsuarioById(id);


            EditarPerfilViewModel viewModel = new EditarPerfilViewModel
            {
                NombreUsuario = usuario.NombreUsuario,
                EmailUsuario = usuario.EmailUsuario,
                DescripcionUsuario = usuario.DescripcionUsuario,
                usuarioActivo = usuario

            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarPerfil(EditarPerfilViewModel model)
        {
            if (!ModelState.IsValid)
                return View("EditarPerfil", model);

            int? id = HttpContext.Session.GetInt32("IDUsuario");
            UsuarioDAL dal = new UsuarioDAL(_context);
            Usuario usuario = dal.GetUsuarioById(id);

            // Comprobar email
            if (usuario.EmailUsuario != model.EmailUsuario)
            {
                if (dal.ExisteEmail(model.EmailUsuario))
                {
                    ModelState.AddModelError("EmailUsuario", "Ya existe un usuario con este correo.");
                    model.usuarioActivo = usuario; // 👈 NECESARIO
                    return View("EditarPerfil", model);
                }
            }

            // Actualizar datos
            usuario.NombreUsuario = model.NombreUsuario;
            usuario.EmailUsuario = model.EmailUsuario;
            usuario.DescripcionUsuario = model.DescripcionUsuario;

            // 📸 SUBIDA DE FOTO (LÓGICA CORRECTA)
            if (model.FotoPerfil != null && model.FotoPerfil.Length > 0)
            {
                // 1️⃣ Borrar foto anterior SOLO si hay nueva
                if (!string.IsNullOrEmpty(usuario.FotoPerfil))
                {
                    string rutaFisica = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        usuario.FotoPerfil.Replace("~/", "")
                    );

                    if (System.IO.File.Exists(rutaFisica))
                        System.IO.File.Delete(rutaFisica);
                }

                // 2️⃣ Subir nueva foto
                string rutaImagen = await FilesHelper.UploadImage(
                    model.FotoPerfil,
                    ImageFolder.Usuario
                );

                // 3️⃣ Guardar ruta
                usuario.FotoPerfil = rutaImagen;
            }



            dal.ActualizarUsuario(usuario);
            if (!string.IsNullOrEmpty(model.Password))
            {
                dal.EditarContra(usuario, model.Password);
            }
            HttpContext.Session.SetString("NombreUsuario", usuario.NombreUsuario);
            HttpContext.Session.SetString("EmailUsuario", usuario.EmailUsuario);

            return RedirectToAction("Cuenta", "Perfil");
        }

        /*public IActionResult EditarPerfil(EditarPerfilViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            // 1. Obtener usuario desde sesión
            int? id = HttpContext.Session.GetInt32("IDUsuario");


            UsuarioDAL dal = new UsuarioDAL(_context);

            // 2. Obtener el usuario real desde la BD
            Usuario usuario = dal.GetUsuarioById(id);


            // 3. Antes de actualizar, comprobar si cambia el email
            if (usuario.EmailUsuario != model.EmailUsuario)
            {
                bool existeEmail = dal.ExisteEmail(model.EmailUsuario);
                if (existeEmail)
                {
                    ModelState.AddModelError("EmailUsuario", "Ya existe un usuario con este correo.");

                    // ❗ MUY IMPORTANTE → VOLVER A LA VISTA Y NO CONTINUAR
                    return View("EditarPerfil", model);
                }
            }

            // 4. Actualizar datos
            usuario.NombreUsuario = model.NombreUsuario;
            usuario.EmailUsuario = model.EmailUsuario;
            usuario.DescripcionUsuario = model.DescripcionUsuario;

            // 5. Guardar cambios en el DAL
            dal.ActualizarUsuario(usuario);
            if(!string.IsNullOrEmpty(model.Password))
            {
                dal.EditarContra(usuario, model.Password);
            }
            

            // 6. Actualizar sesión
            HttpContext.Session.SetString("NombreUsuario", usuario.NombreUsuario);
            HttpContext.Session.SetString("EmailUsuario", usuario.EmailUsuario);

            return RedirectToAction("Cuenta", "Perfil");
        }*/


    }
}

