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
        public IActionResult GeneradorSemanal(int? planSemanalID)
        {
            PlanSemanalDAL planSemanalDAL = new PlanSemanalDAL(_context);
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            RecetaDAL recetaDAL = new RecetaDAL(_context);

            List<Receta> BibliotecaRecetas = GetBiblioteca();
            List<Receta> recetasBetadas = new List<Receta>();

            PlanSemanal planActual = planSemanalDAL.GetPlanSemanalById(planSemanalID);

            // 1.Coger las entradas vacias de un PlanSemanal
            List<EntradaPlane> entradasVacias = entradaPlanDAL.GetEntradasPlanSinRecetaByPlanSemanalID(planSemanalID);

            foreach (EntradaPlane entrada in entradasVacias)
            {
                // recetas ya puestas en el dia de la entrada
                recetasBetadas.AddRange(GetRecetasEntrada(planSemanalID, entrada.FkdiaSemana));

                // entrada que no sea domingo (mira pasado)
                if (entrada.FkdiaSemana < 7)
                {
                    // entrada que no sea lunes (mira futuro)
                    if (entrada.FkdiaSemana > 1)
                    {
                    }
                    else
                    {

                    }
                }



            }







            //  ---------------------------------------------------------------


            // 2.Rellenar con una receta que cumpla x condiciones:
            //      2.1. Que la receta no este ya en el mimso dia
            //      2.2. Que la receta no haya estado presente en el dia anterior ni en el dia futuro
            //          (Si la receta estuvo ayer puede estar mañana)
            //      (Si no hay recetas disponibles que cumplan esos requisitos dejar vacio)
            foreach (EntradaPlane entrada in entradasVacias)
            {
                // Coger entradasdel mismo dia, del anterior y proximo
                (List<Receta>, List<Receta>, List<Receta>) recetasBetadas = GetRecetasUsadasActualAnteriorProximo(planActual, entrada);
                List<Receta> betadasPasado = recetasBetadas.Item1;
                List<Receta> betadasActual = recetasBetadas.Item2;
                List<Receta> betadasFuturo = recetasBetadas.Item3;

                // mirar que la receta no este en el presente
                List<Receta> todasRecetas = GetBiblioteca();

                if (betadasActual.Count > 0)
                {
                    foreach (Receta receta in betadasActual)
                    {
                        todasRecetas.Remove(receta);
                    }
                }

                if (betadasPasado.Count > 0)
                {
                    foreach (Receta receta in betadasPasado)
                    {
                        todasRecetas.Remove(receta);
                    }
                }

                if (betadasFuturo.Count > 0)
                {
                    foreach (Receta receta in betadasFuturo)
                    {
                        todasRecetas.Remove(receta);
                    }
                }




            }
            return View();
        }

        private (List<Receta>, List<Receta>, List<Receta>) GetRecetasUsadasActualAnteriorProximo(PlanSemanal planActual, EntradaPlane entradaActual)
        {
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            RecetaDAL recetaDAL = new RecetaDAL(_context);

            List<Receta> recetasDiaActual = new List<Receta>();
            List<Receta> recetasDiaPasado = new List<Receta>();
            List<Receta> recetasDiaFuturo = new List<Receta>();
            List<EntradaPlane> entradasRecetasBetadas = new List<EntradaPlane>();

            // 1. reciger el dia entero (mismo plan, mismo diaSemana)
            entradasRecetasBetadas = entradaPlanDAL.GetRecetasUsadas(planActual.IdPlanSemanal, entradaActual.FkdiaSemana);
            foreach (EntradaPlane entrada in entradasRecetasBetadas)
            {
                recetasDiaActual.Add(recetaDAL.GetRecetaById(entrada.Fkreceta));
            }

            // 2. recoger del dia anterior
            if (entradaActual.FkdiaSemana > 1)
            {
                entradasRecetasBetadas.Clear();
                entradasRecetasBetadas = entradaPlanDAL.GetRecetasUsadas(planActual.IdPlanSemanal, (entradaActual.FkdiaSemana - 1));
                foreach (EntradaPlane entrada in entradasRecetasBetadas)
                {
                    recetasDiaPasado.Add(recetaDAL.GetRecetaById(entrada.Fkreceta));
                }
            }

            // 3. recoger del dia siguiente
            if (entradaActual.FkdiaSemana < 7)
            {
                entradasRecetasBetadas.Clear();
                entradasRecetasBetadas = entradaPlanDAL.GetRecetasUsadas(planActual.IdPlanSemanal, (entradaActual.FkdiaSemana + 1));
                foreach (EntradaPlane entrada in entradasRecetasBetadas)
                {
                    recetasDiaFuturo.Add(recetaDAL.GetRecetaById(entrada.Fkreceta));
                }
            }

            return (recetasDiaPasado, recetasDiaActual, recetasDiaFuturo);
        }

        private List<Receta> GetRecetasEntrada(int? planSemanalID, int? diaSemana)
        {
            PlanSemanalDAL planSemanalDAL = new PlanSemanalDAL(_context);
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            RecetaDAL recetaDAL = new RecetaDAL(_context);

            List<EntradaPlane> entradasRecetasBetadas = new List<EntradaPlane>();
            List<Receta> recetasBetadas = new List<Receta>();

            // reciger el dia entero (mismo plan, mismo diaSemana)
            entradasRecetasBetadas = entradaPlanDAL.GetRecetasUsadas(planSemanalID, diaSemana);
            foreach (EntradaPlane e in entradasRecetasBetadas)
            {
                Receta r = recetaDAL.GetRecetaById(e.Fkreceta);
                if (r != null)
                    recetasBetadas.Add(r);
            }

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
