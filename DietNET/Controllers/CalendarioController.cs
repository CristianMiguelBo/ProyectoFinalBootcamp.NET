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

        public IActionResult PlanSemanal(DateOnly? inicioSemana)
        {
            int userID = (int)HttpContext.Session.GetInt32("IDUsuario");
            DateOnly lunesHoy = LunesHelper.GetLunes(DateTime.Now);
            DateOnly lunes = inicioSemana ?? lunesHoy;

            // No permitir semanas anteriores a la actual
            if (lunes < lunesHoy)
            {
                lunes = lunesHoy;
            }

            UsuarioDAL usuarioDAL = new UsuarioDAL(_context);
            PlanSemanalDAL planSemanalDAL = new PlanSemanalDAL(_context);
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            TipoComidaDAL tipoComidaDAL = new TipoComidaDAL(_context);
            DiaSemanaDAL diaSemanaDAL = new DiaSemanaDAL(_context);
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            FavoritoDAL favoritoDAL = new FavoritoDAL(_context);

            CalendarioViewModel vm = new CalendarioViewModel();

            // Cargar listas base
            vm.TipoComidas = tipoComidaDAL.GetAllTipoComida();
            vm.DiasDeLaSetmana = diaSemanaDAL.GetAllDiasSemana();

            // Biblioteca recetas
            vm.bibliotecaRecetas = new List<Receta>();
            List<Receta> recetasUsuario = recetaDAL.RecetasByUserID(userID);
            List<Receta> recetasFavoritas = favoritoDAL.GetFavoritasByUsuario(userID);
            vm.bibliotecaRecetas.AddRange(recetasUsuario);
            vm.bibliotecaRecetas.AddRange(recetasFavoritas);

            // Garantizar que existe el plan semanal (y si no, crearlo)
            PlanSemanal planSemanal = planSemanalDAL.GetPlanSemanalByDate(lunes, userID);

            if (planSemanal == null)
            {
                PlanSemanal p = new PlanSemanal();
                p.FkidUsuario = userID;
                p.FkidUsuarioNavigation = usuarioDAL.GetUsuarioById(userID);
                p.InicioSemana = lunes;

                planSemanalDAL.CreatePlanSemanal(p);

                planSemanal = planSemanalDAL.GetPlanSemanalByDate(lunes, userID);

                // Crear entradas vacías (día x tipo)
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

            // Rellena el VM sin nulls
            vm.PlanSemanalActual = planSemanal;

            vm.EntradasPlanSemanaActual = entradaPlanDAL
                .GetAllEntradasPlanByDateAndUserID(lunes, userID);

            vm.PlanesSemanales = planSemanalDAL
                .GetAllPlanesSemanalesByUserID(userID);

            vm.PrimerDia = vm.PlanSemanalActual.InicioSemana.Value;
            vm.UltimoDia = vm.PrimerDia.Value.AddDays(6);

            string mes = vm.PrimerDia.Value.ToString("dd-MMM-yyyy");
            vm.Mes = mes.Substring(3, 3) + ".";

            if (vm.PrimerDia.Value.Month != vm.UltimoDia.Value.Month)
            {
                mes = vm.UltimoDia.Value.ToString("dd-MMM-yyyy");
                vm.Mes += " y " + mes.Substring(3, 3) + ".";
            }

            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AsignarRecetaASlot(int idPlanSemanal, int idDiaSemana, int idTipoComida, int idReceta)
        {
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);

            bool añadida = entradaPlanDAL.AsignarRecetaASlot(idPlanSemanal, idDiaSemana, idTipoComida, idReceta);

            if (!añadida)
            {
                TempData["MensajeCalendario"] = "⚠️ Esta receta ya estaba añadida en este día y comida.";
            }

            return RedirectToAction(nameof(PlanSemanal));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult QuitarRecetaDeEntrada(int idEntradaPlan)
        {
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            entradaPlanDAL.QuitarRecetaDeEntrada(idEntradaPlan);

            return RedirectToAction(nameof(PlanSemanal));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GeneradorSemanal(int idPlanSemanal)
        {
            PlanSemanalDAL planSemanalDAL = new PlanSemanalDAL(_context);
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);

            PlanSemanal planActual = planSemanalDAL.GetPlanSemanalById(idPlanSemanal);

            // 1.Coger las entradas vacias de un PlanSemanal
            List<EntradaPlane> entradasVacias = entradaPlanDAL.GetEntradasPlanSinRecetaByPlanSemanalID(idPlanSemanal);

            // 2.Rellenar con una receta que cumpla x condiciones:
            //      2.1. Que la receta no este ya en el mimso dia
            //      2.2. Que la receta no haya estado presente en el dia anterior
            //      (Si no hay recetas disponibles que cumplan esos requisitos dejar vacio)
            foreach (EntradaPlane entrada in entradasVacias)
            {
                // Coger entradasdel mismo dia, del anterior y proximo
                List<Receta> recetasParaRellenar = GetRecetasUsadasActualAnteriorProximo(planActual, entrada);

                GetBiblioteca();
            }

            return View();
        }

        private List<Receta> GetRecetasUsadasActualAnteriorProximo(PlanSemanal planActual, EntradaPlane entradaActual)
        {
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            List<Receta> recetasBetadas = new List<Receta>();

            // 1. reciger el dia entero (mismo plan, mismo diaSemana)
            recetasBetadas.AddRange(entradaPlanDAL.GetRecetasUsadas(planActual.IdPlanSemanal, entradaActual.FkdiaSemana));

            if (entradaActual.FkdiaSemana > 1)
            {
                recetasBetadas.AddRange(entradaPlanDAL.GetRecetasUsadas(planActual.IdPlanSemanal, (entradaActual.FkdiaSemana - 1)));
            }

            // 2. recoger del dia anterior
            // 3. recoger del dia siguiente

            return recetasBetadas;
        }

        private List<Receta> GetBiblioteca()
        {
            List<Receta> biblioteca = new List<Receta>();
            int userID = (int)HttpContext.Session.GetInt32("IDUsuario");

            RecetaDAL recetaDAL = new RecetaDAL(_context);
            FavoritoDAL favoritoDAL = new FavoritoDAL(_context);

            List<Receta> recetasUsuario = recetaDAL.RecetasByUserID(userID);
            List<Receta> recetasFavoritas = favoritoDAL.GetFavoritasByUsuario(userID);

            biblioteca.AddRange(recetasUsuario);
            biblioteca.AddRange(recetasFavoritas);

            return biblioteca;
        }

    }
}
