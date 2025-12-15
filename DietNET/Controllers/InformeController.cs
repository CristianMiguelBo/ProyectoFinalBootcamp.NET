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

            List<RecetaIngrediente> listRecetaIngrediente = recetasIngredientesDAL.GetRecetaIngredienteByIdPlanSemanal(IdPlanSemanal);

            model.ListaCompraIngredientes = CrearListaCompra(listRecetaIngrediente);


            model.FechaInicioSemana = planSemanalDAL.GetPlanSemanalById(IdPlanSemanal).InicioSemana.ToString();
            model.NombreUsuario = HttpContext.Session.GetString("NombreUsuario");

            return new ViewAsPdf("ListaCompra", model)
            {
                FileName = $"Compra_{model.NombreUsuario}_{model.FechaInicioSemana}.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait
            };
        }

        public List<RecetaIngredienteCompra> CrearListaCompra(List<RecetaIngrediente> listRecetaIngrediente)
        {
            IngredienteDAL ingredienteDAL = new IngredienteDAL(_context);
            UnidadDAL unidadDAL = new UnidadDAL(_context);

            try
            {
                var listaCompra = listRecetaIngrediente
                    .GroupBy(ri => new
                    {
                        ri.FkidUnidad,
                        ri.FkidIngrediente
                    })
                    .Select(g => new RecetaIngredienteCompra
                    {
                        NombreIngredientes = ingredienteDAL.GetIngredienteById(g.Key.FkidIngrediente.Value).NombreIngredientes,
                        Cantidad = g.Sum(ri => ri.Cantidad),
                        DescripcionUnidad = unidadDAL.GetUnidadById(g.Key.FkidUnidad.Value).DescripcionUnidad
                    })
                    .ToList();
                return listaCompra;
            }
            catch (Exception ex)
            {
                // Manejar la excepción según sea necesario (por ejemplo, registrar el error)
                Console.WriteLine($"Error al crear la lista de compra: {ex.Message}");
                return null;
            }
        }
    }
}
