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

            CalendarioViewModel vm = new CalendarioViewModel();

            vm.planesSemanales = planSemanalDAL
                .GetAllPlanesSemanalesByUserID(HttpContext.Session.GetInt32("IDUsuario"));

            DateOnly lunes = LunesHelper.GetLunes(DateTime.Now);

            vm.planSemanalActual = planSemanalDAL
                .GetPlanSemanalByDate(lunes, HttpContext.Session.GetInt32("IDUsuario"));

            vm.entradasPlanSemanaActual = entradaPlanDAL
                .GetAllEntradasPlanByDateAndUserID(lunes, HttpContext.Session.GetInt32("IDUsuario"));

            vm.PrimerDia = vm.planSemanalActual.InicioSemana.Value;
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

                    List<TipoComida> tiposComida = tipoComidaDAL.GetAllTipoComida();
                    List<DiaSemana> diasSemana = diaSemanaDAL.GetAllDiasSemana();

                    foreach (DiaSemana dia in diasSemana)
                    {
                        foreach (TipoComida tipo in tiposComida)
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
