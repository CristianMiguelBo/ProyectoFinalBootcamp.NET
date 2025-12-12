using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.ViewModels;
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

        CrearRecetaViewModel view = new CrearRecetaViewModel();
        view.CheckTiposComida = tipoComidaDAL.GetAllTipoComida();
        view.ListaIngredientes = ingredienteDAL.GetAllIngredientesIdDesc();

        return View(view);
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
