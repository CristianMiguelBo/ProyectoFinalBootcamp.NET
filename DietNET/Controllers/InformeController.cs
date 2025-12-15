using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;
using System.Linq;

namespace DietNET.Controllers
{
    public class InformeController : Controller
    {
        private readonly DietNetContext _context;

        public InformeController(DietNetContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult CrearListaCompraPDF(int IdPlanSemanal)
        {
            var model = new ListaCompraViewModel();
            RecetasIngredientesDAL recetasIngredientesDAL = new RecetasIngredientesDAL(_context);
            PlanSemanalDAL planSemanalDAL = new PlanSemanalDAL(_context);
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);

            model.ListaRecetaIngredientes = entradaPlanDAL.GetEntradasPlanByIdPlanSemanalPDF(IdPlanSemanal);

            model.FechaInicioSemana = planSemanalDAL.GetPlanSemanalById(IdPlanSemanal).InicioSemana.ToString();
            model.NombreUsuario = HttpContext.Session.GetString("NombreUsuario");

            return new ViewAsPdf("ListaCompra", model)
            {
                FileName = $"Compra_{model.NombreUsuario}_{model.FechaInicioSemana}.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait
            };
        }

    }
}
