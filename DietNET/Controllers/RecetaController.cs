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

    [HttpPost]
    public IActionResult Crear(CrearRecetaViewModel model)
    {
        return View(model);
    }

        [HttpGet]
    public IActionResult Receta()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Favorita([FromBody] FavoritaRequest request)
    {
        string email = HttpContext.Session.GetString("EmailUsuario");

        if (email == null)
            return Json(new { success = false });

        var usuarioDAL = new UsuarioDAL(_context);
        var favoritoDAL = new FavoritoDAL(_context);

        var usuario = usuarioDAL.ObtenerUsuarioPorEmail(email);
        if (usuario == null)
            return Json(new { success = false });

        bool nuevoEstado = favoritoDAL.Favorito(usuario.IdUsuario, request.idReceta);

        return Json(new { success = true, favorita = nuevoEstado });
    }

    public class FavoritaRequest
    {
        public int idReceta { get; set; }
    }
}
}
