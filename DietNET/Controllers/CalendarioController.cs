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
            BorrarRecetaDeEntrada(idEntradaPlan);

            return RedirectToAction(nameof(PlanSemanal));
        }

        public void BorrarRecetaDeEntrada(int idEntradaPlan)
        {
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            entradaPlanDAL.QuitarRecetaDeEntrada(idEntradaPlan);
        }

        [HttpGet]
        public IActionResult BorrarEntradasDelPlanSemanalActual(int? planSemanalID)
        {
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            List<EntradaPlane> ListaEntradas = entradaPlanDAL.GetEntradasPlanByPlanSemanalIDSmall(planSemanalID);

            foreach (var entrada in ListaEntradas)
            {
                BorrarRecetaDeEntrada(entrada.IdEntradaPlan);
            }

            PlanSemanalDAL planSemanalDAL = new PlanSemanalDAL(_context);
            PlanSemanal planActual = planSemanalDAL.GetPlanSemanalById(planSemanalID);

            return RedirectToAction(nameof(PlanSemanal), new { inicioSemana = planActual.InicioSemana });
        }

        public IActionResult GeneradorSemanal(int? planSemanalID)
        {
            // 1. Inicialización de herramientas
            PlanSemanalDAL planSemanalDAL = new PlanSemanalDAL(_context);
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            RecetaDAL recetaDAL = new RecetaDAL(_context);

            // Necesitamos un generador de números aleatorios
            Random random = new Random();

            // 2. Obtener la "Bolsa" de recetas disponibles (Usuario + Favoritos)
            List<Receta> bibliotecaRecetas = recetaDAL.GetAllReceta();//GetBiblioteca();

            // Si no hay recetas en la biblioteca, no podemos generar nada
            if (bibliotecaRecetas == null || bibliotecaRecetas.Count == 0)
            {
                TempData["MensajeCalendario"] = "⚠️ No tienes recetas en tu biblioteca para generar un plan.";
                return RedirectToAction(nameof(PlanSemanal));
            }

            // 3. Obtener el plan y sus huecos vacíos
            PlanSemanal planActual = planSemanalDAL.GetPlanSemanalById(planSemanalID);
            List<EntradaPlane> entradasVacias = entradaPlanDAL.GetEntradasPlanByPlanSemanalIDSmall(planSemanalID);

            // 4. Iterar sobre cada hueco vacío
            foreach (EntradaPlane entrada in entradasVacias)
            {
                // A. Obtener recetas prohibidas (Ya usadas hoy, ayer o mañana)
                // Nota: Al usar _context compartido, si asignamos una receta en la iteración 1,
                // la iteración 2 la detectará como "usada" correctamente.
                var (usadasAyer, usadasHoy, usadasManana) = GetRecetasUsadasActualAnteriorProximo(planActual, entrada);

                // Creamos un HashSet de IDs prohibidos para búsqueda rápida
                HashSet<int> idsProhibidos = new HashSet<int>();

                idsProhibidos.UnionWith(usadasAyer.Select(r => r.IdReceta));
                idsProhibidos.UnionWith(usadasHoy.Select(r => r.IdReceta));
                idsProhibidos.UnionWith(usadasManana.Select(r => r.IdReceta));

                // B. Filtrar candidatos: Recetas de la biblioteca que NO estén en prohibidas
                List<Receta> candidatos = bibliotecaRecetas
                                            .Where(r => !idsProhibidos.Contains(r.IdReceta))
                                            .ToList();

                // C. Asignación aleatoria (Si hay candidatos válidos)
                if (candidatos.Count > 0)
                {
                    int indexAleatorio = random.Next(candidatos.Count);
                    Receta recetaElegida = candidatos[indexAleatorio];

                    // D. Guardar en Base de Datos
                    // Usamos el método que ya tenías para asignar
                    entradaPlanDAL.AsignarRecetaASlot(
                        planSemanalID.Value,
                        (int)entrada.FkdiaSemana,
                        (int)entrada.FktipoComida,
                        recetaElegida.IdReceta
                    );
                }
            }

            TempData["MensajeCalendario"] = "✅ Plan semanal generado automáticamente.";
            //return View("PlanSemanal", new { inicioSemana = planActual.InicioSemana });
            return RedirectToAction(nameof(PlanSemanal), new { inicioSemana = planActual.InicioSemana });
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
