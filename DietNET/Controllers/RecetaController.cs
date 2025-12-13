using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace DietNET.Controllers
{

    public class RecetaController : Controller
    {
        private readonly ILogger<RecetaController> _logger;
        private readonly DietNetContext _context;


        public RecetaController(ILogger<RecetaController> logger, DietNetContext context)
        {
            _logger = logger;
            _context = context;
        }
        [HttpGet]
        public IActionResult CrearReceta()
        {
            TipoComidaDAL tipoComidaDAL = new TipoComidaDAL(_context);
            IngredienteDAL ingredienteDAL = new IngredienteDAL(_context);
            UnidadDAL unidadDAL = new UnidadDAL(_context);

            CrearRecetaViewModel view = new CrearRecetaViewModel();
            view.CheckTiposComida = tipoComidaDAL.GetAllTipoComida();
            view.ListaIngredientes = ingredienteDAL.GetAllIngredientesIdDesc();
            view.ListaUnidades = unidadDAL.GetAllUnidad();

            return View(view);
        }

        [HttpPost]
        public IActionResult CrearReceta(CrearRecetaViewModel model)
        {
            if (!ModelState.IsValid)
                return View("CrearReceta", model);
            
            // img guardar en wwwroot y poner ruta en receta (docu en drive)
            string imgPath = UploadImage(model.ImagenReceta).Result;

            if (imgPath.IsNullOrEmpty())
            {
                ModelState.AddModelError("ImagenReceta", "Error al subir la imagen.");
                return View("CrearReceta", model);
            }

            // comprobar si existe receta con mismo titulo para el mismo usuario
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            Receta recetaExistente = recetaDAL.GetRecetaByIdUsuarioTitulo(
                HttpContext.Session.GetInt32("IDUsuario").Value, 
                model.Titulo );

            if (recetaExistente != null)
                return View("CrearReceta", model);
            
            // crear receta
            Receta newReceta = new Receta
            {
                FkidUsuario = HttpContext.Session.GetInt32("IDUsuario").Value,
                Titulo = model.Titulo,
                Descripcion = model.Descripcion,
                TiempoPreparacionMin = model.TiempoPreparacionMin,
                Comensales = model.Comensales,
                MeGusta = 0,
                ImgRecetaRuta = imgPath,
                FkidDificultad = null,
                EsPublica = true
            };

            recetaDAL.CreateReceta(newReceta);
            Receta recetaCreada = recetaDAL.GetRecetaByIdUsuarioTitulo(
                newReceta.FkidUsuario,
                newReceta.Titulo);

            // crear pasoReceta
            PasosRecetaDAL pasosRecetaDAL = new PasosRecetaDAL(_context);
            
            if (model.Pasos == null)
                return View("CrearReceta", model);

            for (int i = 0; i < model.Pasos.Count(); i++)
            {
                pasosRecetaDAL.CreatePasosReceta(new PasoReceta
                {
                    FkidReceta = recetaCreada.IdReceta,
                    DescripcionPaso = model.Pasos[i],
                    Paso = i + 1
                });
            }

            // crear RecetaIngrediente
            RecetasIngredientesDAL recetasIngredientesDAL = new RecetasIngredientesDAL(_context);
            if (model.Ingredietes == null || model.Unidades == null || model.Cantidades == null)
                return View("CrearReceta", model);

            for (int i = 0; i < model.Ingredietes.Count(); i++)
            {
                recetasIngredientesDAL.CreateRecetasIngredientes(new RecetaIngrediente
                {
                    FkidReceta = recetaCreada.IdReceta,
                    FkidIngrediente = model.Ingredietes[i],
                    Cantidad = model.Cantidades[i],
                    FkidUnidad = model.Unidades[i]
                });
            }

            // Crear RecetaTipocomida
            RecetaTipoComidasDAL recetaTipoComidasDAL = new RecetaTipoComidasDAL(_context);
            if (model.TiposComida == null)
                return View("CrearReceta", model);

            for (int i = 0; i < model.TiposComida.Count(); i++)
            {
                recetaTipoComidasDAL.CreateRecetaTipoComida(new RecetaTipoComida
                {
                    FkidReceta = recetaCreada.IdReceta,
                    FkidTipoComida = model.TiposComida[i]
                });
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<string> UploadImage(IFormFile imagen)
        {
            if (imagen != null && imagen.Length > 0)
            {
                // Carpeta donde se guardarán las imágenes
                var rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/recursos/uploads");

                // Crear carpeta si no existe
                if (!Directory.Exists(rutaCarpeta))
                {
                    Directory.CreateDirectory(rutaCarpeta);
                }

                // Nombre único para evitar colisiones
                var nombreArchivo = Path.GetFileName(imagen.FileName);
                var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                // Guardar archivo
                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await imagen.CopyToAsync(stream);
                }

                return "~/recursos/uploads/" + nombreArchivo;

            }
            else
            {
                return "";
            }

        }
    



        [HttpGet]
    public ActionResult DetallesReceta(int id)
        {
            var recetaDAL = new RecetaDAL(_context);
            var usuarioDAL = new UsuarioDAL(_context);
            var favoritoDAL = new FavoritoDAL(_context);

            Receta receta = recetaDAL.GetRecetaById(id);

            if (receta == null)
                return RedirectToAction("Index", "Home");

            int? idUsuario = HttpContext.Session.GetInt32("IDUsuario");
            bool esFavorita = false;

            if (id != null)
            {
                var usuario = usuarioDAL.GetUsuarioById(idUsuario);

                if (usuario != null)
                    esFavorita = favoritoDAL.EsFavorita(usuario.IdUsuario, id);
            }

            var vm = new RecetaViewModel
            {
                recetaDetails = receta,
                esFavorita = esFavorita
            };

            return View(vm);
    }
       

        [HttpPost]
    public IActionResult Favorita([FromBody] FavoritaRequest request)
    {
            int? id = HttpContext.Session.GetInt32("IDUsuario");
           
            if (id == null)
            return Json(new { success = false });

        var usuarioDAL = new UsuarioDAL(_context);
        var favoritoDAL = new FavoritoDAL(_context);

            Usuario usuario = usuarioDAL.GetUsuarioById(id);
            if (usuario == null)
            return Json(new { success = false });

        bool nuevoEstado = favoritoDAL.Favorito(usuario.IdUsuario, request.idReceta);

        return Json(new { success = true, favorita = nuevoEstado });
    }

        [HttpGet]
    public IActionResult EliminarReceta(int IdReceta)
    {    
         RecetaDAL recetaDAL = new RecetaDAL(_context);
         PasosRecetaDAL pasosRecetaDAL = new PasosRecetaDAL(_context);
         RecetasIngredientesDAL recetasIngredientesDAL = new RecetasIngredientesDAL(_context);
         RecetaTipoComidasDAL recetaTipoComidasDAL = new RecetaTipoComidasDAL(_context);
         FavoritoDAL favoritoDAL = new FavoritoDAL(_context);

        bool esBorradaPasoReceta = pasosRecetaDAL.DeletePasosRecetaByRecetaId(IdReceta);
        bool esBorradaRecetaIngrediente = recetasIngredientesDAL.DeleteRecetaIngredienteByRecetaId(IdReceta);
        bool esBorradaRecetaTipoComida = recetaTipoComidasDAL.DeleteRecetaTipoComidasByRecetaId(IdReceta);
        bool esBorradaRecetaFav = favoritoDAL.EliminarFavoritoByIdReceta(IdReceta);
        bool esBorradaReceta = recetaDAL.DeleteRecetaById(IdReceta);

        return RedirectToAction("Cuenta", "Perfil");
    }

    public class FavoritaRequest
    {
        public int idReceta { get; set; }
    }
}
}
