using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.ViewModels;
using DietNET.Services;
using DietNET.Tools;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> CrearReceta(CrearRecetaViewModel model)
        {
            TipoComidaDAL tipoComidaDAL = new TipoComidaDAL(_context);
            IngredienteDAL ingredienteDAL = new IngredienteDAL(_context);
            UnidadDAL unidadDAL = new UnidadDAL(_context);
            model.CheckTiposComida = tipoComidaDAL.GetAllTipoComida();
            model.ListaIngredientes = ingredienteDAL.GetAllIngredientesIdDesc();
            model.ListaUnidades = unidadDAL.GetAllUnidad();

            if (!ModelState.IsValid)
                return View("CrearReceta", model);

            int usuarioId = HttpContext.Session.GetInt32("IDUsuario") ?? 0;
            RecetaService recetaService = new RecetaService(_context);
            var (success, error) = await recetaService.CrearRecetaTransactionalAsync(model, usuarioId);

            if (!success)
            {
                ModelState.AddModelError("", error ?? "Error al crear la receta.");
                return View("CrearReceta", model);
            }

            return RedirectToAction("Index", "Home");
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
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            

            pasosRecetaDAL.DeletePasosRecetaByRecetaId(IdReceta);
            recetasIngredientesDAL.DeleteRecetaIngredienteByRecetaId(IdReceta);
            recetaTipoComidasDAL.DeleteRecetaTipoComidasByRecetaId(IdReceta);
            favoritoDAL.EliminarFavoritoByIdReceta(IdReceta);
            var entradasPlan = entradaPlanDAL.GetEntradasPlanByIdReceta(IdReceta);

            foreach (var entrada in entradasPlan)
            {
                entradaPlanDAL.QuitarRecetaDeEntrada(entrada.IdEntradaPlan);
            }

            string imgRecetaRuta = recetaDAL.GetRecetaById(IdReceta).ImgRecetaRuta;
            FilesHelper.DeleteImage(imgRecetaRuta, ImageFolder.Receta);

            recetaDAL.DeleteRecetaById(IdReceta);

            return RedirectToAction("Cuenta", "Perfil");
        }

        public class FavoritaRequest
        {
            public int idReceta { get; set; }
        }

        [HttpGet]
        public IActionResult EditarReceta(int id)
        {
            //Datos para el funcionamiento del js
            TipoComidaDAL tipoComidaDAL = new TipoComidaDAL(_context);
            IngredienteDAL ingredienteDAL = new IngredienteDAL(_context);
            UnidadDAL unidadDAL = new UnidadDAL(_context);
            EditarRecetaViewModel view = new EditarRecetaViewModel();
            
            view.CheckTiposComida = tipoComidaDAL.GetAllTipoComida();
            view.ListaIngredientes = ingredienteDAL.GetAllIngredientesIdDesc();
            view.ListaUnidades = unidadDAL.GetAllUnidad();

            // recuperar datos de la receta a editar
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            Receta receta = recetaDAL.GetRecetaByIdSmall(id);

            view.IdReceta = receta.IdReceta;
            view.Titulo = receta.Titulo;
            view.Descripcion = receta.Descripcion;
            view.Comensales = receta.Comensales;
            view.TiempoPreparacionMin = receta.TiempoPreparacionMin;
            view.ImgRecetaRuta = receta.ImgRecetaRuta;
            
            RecetaTipoComidasDAL recetaTipoComidasDAL = new RecetaTipoComidasDAL(_context);
            view.TiposComidaReceta = recetaTipoComidasDAL.GetRecetaTipoComidasByRecetaId(id);

            PasosRecetaDAL pasosRecetaDAL = new PasosRecetaDAL(_context);
            view.PasosReceta = pasosRecetaDAL.GetPasosRecetaByIdReceta(id);

            RecetasIngredientesDAL recetasIngredientesDAL = new RecetasIngredientesDAL(_context);
            view.RecetasIngrediente = recetasIngredientesDAL.GetRecetaIngredientesByRecetaId(id);

            return View(view);
        }

        [HttpPost]
        public async Task<IActionResult> EditarReceta(EditarRecetaViewModel model)
        {
            //Datos para el funcionamiento del js
            TipoComidaDAL tipoComidaDAL = new TipoComidaDAL(_context);
            IngredienteDAL ingredienteDAL = new IngredienteDAL(_context);
            UnidadDAL unidadDAL = new UnidadDAL(_context);
            model.CheckTiposComida = tipoComidaDAL.GetAllTipoComida();
            model.ListaIngredientes = ingredienteDAL.GetAllIngredientesIdDesc();
            model.ListaUnidades = unidadDAL.GetAllUnidad();

            if (model.ImagenReceta == null)
            {
                ModelState.Remove(nameof(model.ImagenReceta));
            }

            // recuperar datos de la receta a editar
            if (!ModelState.IsValid)
                return View(model);

            int usuarioId = HttpContext.Session.GetInt32("IDUsuario") ?? 0;
            RecetaService recetaService = new RecetaService(_context);

            var (success, error) = await recetaService.EditarRecetaTransactionalAsync(model, usuarioId);

            if (!success)
            {
                ModelState.AddModelError("", error ?? "Error al editar la receta.");
                return View(model);
            }

            // Redirigir donde proceda (ej. página de perfil)
            return RedirectToAction("Cuenta", "Perfil");
        }
    }
}
