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
            // 1. Validaciones básicas e inicialización (SIN CAMBIOS)
            if (planSemanalID == null) return RedirectToAction(nameof(PlanSemanal));

            PlanSemanalDAL planSemanalDAL = new PlanSemanalDAL(_context);
            EntradaPlanDAL entradaPlanDAL = new EntradaPlanDAL(_context);
            RecetaDAL recetaDAL = new RecetaDAL(_context);
            Random random = new Random();

            // Carga Masiva (Eager Loading)
            List<Receta> bibliotecaRecetas = recetaDAL.GetAllReceta();

            // Obtener info del plan (para el return final)
            PlanSemanal planActual = planSemanalDAL.GetPlanSemanalById(planSemanalID);

            if (planActual == null) return RedirectToAction(nameof(PlanSemanal));

            if (bibliotecaRecetas == null || bibliotecaRecetas.Count == 0)
            {
                TempData["MensajeCalendario"] = "⚠️ No tienes recetas en tu biblioteca.";
                return RedirectToAction(nameof(PlanSemanal), new { inicioSemana = planActual.InicioSemana });
            }

            // Traemos TODAS las entradas del plan (llenas y vacías)
            List<EntradaPlane> todasLasEntradas = entradaPlanDAL.GetEntradasPlanByPlanSemanalIDSmall(planSemanalID);

            // Separamos en memoria las que vamos a rellenar
            List<EntradaPlane> entradasVacias = todasLasEntradas
                                                .Where(e => e.Fkreceta == null)
                                                .ToList();

            if (entradasVacias.Count == 0)
            {
                TempData["MensajeCalendario"] = "⚠️ El plan ya está completo.";
                return RedirectToAction(nameof(PlanSemanal), new { inicioSemana = planActual.InicioSemana });
            }

            // Mapa de Uso en Memoria (SIN CAMBIOS)
            Dictionary<int, HashSet<int>> mapaUsoSemanal = new Dictionary<int, HashSet<int>>();
            for (int i = 1; i <= 7; i++) mapaUsoSemanal[i] = new HashSet<int>();

            foreach (var ent in todasLasEntradas.Where(e => e.Fkreceta != null))
            {
                if (ent.FkdiaSemana.HasValue)
                {
                    mapaUsoSemanal[ent.FkdiaSemana.Value].Add(ent.Fkreceta.Value);
                }
            }


            // -----------------------------------------------------------------------
            // 3. El Bucle Rápido (Corregido para relación N:M)
            // -----------------------------------------------------------------------
            foreach (EntradaPlane entrada in entradasVacias)
            {
                int diaActual = entrada.FkdiaSemana.Value;
                int tipoComidaId = entrada.FktipoComida.Value; // <-- ID del TipoComida que buscamos
                int diaAyer = diaActual - 1;
                int diaManana = diaActual + 1;

                // ... [Restricciones temporales (idsProhibidos)] ...

                // Construimos la lista de IDs prohibidos (sin cambios)
                HashSet<int> idsProhibidos = new HashSet<int>();

                // Restricciones temporales (Hoy, Ayer, Mañana)
                idsProhibidos.UnionWith(mapaUsoSemanal[diaActual]);
                if (diaAyer >= 1) idsProhibidos.UnionWith(mapaUsoSemanal[diaAyer]);
                if (diaManana <= 7) idsProhibidos.UnionWith(mapaUsoSemanal[diaManana]);


                // ** CAMBIO CLAVE AQUÍ: Filtrado N:M **
                List<Receta> candidatos = bibliotecaRecetas
                                            // 1. Filtramos por el TipoComida usando la colección de navegación
                                            // (Asumiendo que la propiedad se llama 'FktipoComidas' o similar)
                                            // Usamos Any() para verificar si la colección contiene el ID necesario.
                                            .Where(r => r.RecetaTipoComida.Any(tc => tc.FkidTipoComida == tipoComidaId))

                                            // 2. Filtramos por las recetas que no se hayan usado recientemente
                                            .Where(r => !idsProhibidos.Contains(r.IdReceta))
                                            .ToList();

                // ... [Resto de la lógica de asignación (SIN CAMBIOS)] ...

                if (candidatos.Count > 0)
                {
                    // Elegir receta
                    Receta elegida = candidatos[random.Next(candidatos.Count)];

                    // A. MODIFICAR EL OBJETO EN MEMORIA
                    entrada.Fkreceta = elegida.IdReceta;

                    // B. ACTUALIZAR EL MAPA EN MEMORIA (para la siguiente iteración)
                    mapaUsoSemanal[diaActual].Add(elegida.IdReceta);
                }
            }

            _context.SaveChanges();

            TempData["MensajeCalendario"] = "✅ Plan generado en tiempo récord.";
            return RedirectToAction(nameof(PlanSemanal), new { inicioSemana = planActual.InicioSemana });
        }

    }
}
