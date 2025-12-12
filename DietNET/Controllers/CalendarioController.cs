using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.ViewModels;
using DietNET.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DietNET.Controllers
{
    public class CalendarioController : Controller
    {
        private readonly DietNetContext _context;

        public CalendarioController(DietNetContext context)
        {
            _context = context;
        }

        public IActionResult PlanSemanal()
        {
            UsuarioDAL usuarioDAL = new UsuarioDAL(_context);
            PlanSemanalDAL planSemanalDAL = new PlanSemanalDAL(_context);
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            TipoComidaDAL tipoComidaDAL = new TipoComidaDAL(_context);
            DiaSemanaDAL diaSemanaDAL = new DiaSemanaDAL(_context);
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            FavoritoDAL favoritoDAL = new FavoritoDAL(_context);

            CalendarioViewModel vm = new CalendarioViewModel();

            vm.bibliotecaRecetas = new List<Receta>();
            List<Receta> recetasUsuario = recetaDAL.RecetasByUserID(HttpContext.Session.GetInt32("IDUsuario"));
            List<Receta> recetasFavoritas = favoritoDAL.GetFavoritasByUsuario(HttpContext.Session.GetInt32("IDUsuario"));
            vm.bibliotecaRecetas.AddRange(recetasUsuario);
            vm.bibliotecaRecetas.AddRange(recetasFavoritas);

            vm.TipoComidas = tipoComidaDAL.GetAllTipoComida();

            vm.DiasDeLaSetmana = diaSemanaDAL.GetAllDiasSemana();

            vm.PlanesSemanales = planSemanalDAL
                .GetAllPlanesSemanalesByUserID(HttpContext.Session.GetInt32("IDUsuario"));

            DateOnly lunes = LunesHelper.GetLunes(DateTime.Now);

            vm.PlanSemanalActual = planSemanalDAL
                .GetPlanSemanalByDate(lunes, HttpContext.Session.GetInt32("IDUsuario"));

            vm.EntradasPlanSemanaActual = entradaPlanDAL
                .GetAllEntradasPlanByDateAndUserID(lunes, HttpContext.Session.GetInt32("IDUsuario"));

            vm.PrimerDia = vm.PlanSemanalActual.InicioSemana.Value;
            vm.UltimoDia = vm.PrimerDia.Value.AddDays(6);

            string mes = vm.PrimerDia.Value.ToString("dd-MMM-yyyy");
            vm.Mes = mes.Substring(3, 3) + ".";

            if (vm.PrimerDia.Value.Month != vm.UltimoDia.Value.Month)
            {
                mes = vm.UltimoDia.Value.ToString("dd-MMM-yyyy");
                vm.Mes += " y " + mes.Substring(3, 3) + ".";
            }

            int userID = (int)HttpContext.Session.GetInt32("IDUsuario");

            // el plan no existe
            PlanSemanal planSemanal = planSemanalDAL.GetPlanSemanalByDate(lunes, userID);
            if (planSemanal == null)
            {
                // crear Plan semanal
                PlanSemanal p = new PlanSemanal();
                p.FkidUsuario = userID;
                p.FkidUsuarioNavigation = usuarioDAL.GetUsuarioById(userID);
                p.InicioSemana = lunes;

                if (planSemanalDAL.CreatePlanSemanal(p) != 0)
                {
                    planSemanal = planSemanalDAL.GetPlanSemanalByDate(lunes, userID);

                    foreach (DiaSemana dia in vm.DiasDeLaSetmana)
                    {
                        foreach (TipoComida tipo in vm.TipoComidas)
                        {
                            EntradaPlane entradaPlan = new EntradaPlane();

                            entradaPlan.FkplanSemanal = planSemanal.IdPlanSemanal;
                            entradaPlan.FkplanSemanalNavigation = planSemanal;
                            entradaPlan.FkdiaSemana = dia.IdDiaSemana;
                            entradaPlan.FkdiaSemanaNavigation = dia;
                            entradaPlan.FktipoComida = tipo.IdTipoComida;
                            entradaPlan.FktipoComidaNavigation = tipo;

                            entradaPlanDAL.CreateEntradaPlan(entradaPlan);
                        }
                    }

                }
            }

            return View(vm);
        }


    }
}
