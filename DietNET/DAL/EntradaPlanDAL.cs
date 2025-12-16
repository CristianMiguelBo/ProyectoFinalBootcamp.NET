using DietNET.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DietNET.DAL
{
    public class EntradaPlanDAL
    {

        private readonly DietNetContext _context;

        public EntradaPlanDAL()
        {
            _context = new DietNetContext();
        }
        public EntradaPlanDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<EntradaPlane> GetAllEntradaPlanes()
        {
            // todo - Test GetAllEntradaPlanes
            return _context.EntradaPlanes
                .Include(e => e.FkplanSemanalNavigation)
                .Include(e => e.FkdiaSemanaNavigation)
                .Include(e => e.FktipoComidaNavigation)
                .Include(e => e.FkrecetaNavigation)
                .Include(e => e.FkingredienteNavigation)
                .ToList();
        }

        public EntradaPlane GetEntradaPlanById(int idEntradaPlan)
        {
            // todo - Test GetEntradaPlanById
            EntradaPlane? entradaPlan = _context.EntradaPlanes
                .Include(e => e.FkplanSemanalNavigation)
                .Include(e => e.FkdiaSemanaNavigation)
                .Include(e => e.FktipoComidaNavigation)
                .Include(e => e.FkrecetaNavigation)
                .Include(e => e.FkingredienteNavigation)
                .FirstOrDefault(e => e.IdEntradaPlan == idEntradaPlan);

            return entradaPlan;
        }

        public List<EntradaPlane> GetEntradasPlanByIdReceta(int? IdReceta)
        {

            return _context.EntradaPlanes
                .Where(e => e.Fkreceta == IdReceta)
                .ToList();
        }

        public List<EntradaPlane> GetAllEntradasPlanByUserID(int? userID)
        {
            if (userID == null) return new List<EntradaPlane>();

            return _context.EntradaPlanes
                .Include(e => e.FkplanSemanalNavigation)
                .Include(e => e.FkdiaSemanaNavigation)
                .Include(e => e.FktipoComidaNavigation)
                .Include(e => e.FkrecetaNavigation)
                .Include(e => e.FkingredienteNavigation)
                .Where(e => e.FkplanSemanalNavigation.FkidUsuario == userID)
                .ToList();
        }

        public List<EntradaPlane> GetAllEntradasPlanByDateAndUserID(DateOnly date, int? userID)
        {
            if (userID == null) return new List<EntradaPlane>();

            return _context.EntradaPlanes
                .Include(e => e.FkplanSemanalNavigation)
                .Include(e => e.FkdiaSemanaNavigation)
                .Include(e => e.FktipoComidaNavigation)
                .Include(e => e.FkrecetaNavigation)
                .Include(e => e.FkingredienteNavigation)
                .Where(e => e.FkplanSemanalNavigation.FkidUsuario == userID
                         && e.FkplanSemanalNavigation.InicioSemana == date)
                .ToList();
        }

        public List<EntradaPlane> GetEntradasPlanByPlanSemanalID(int? planSemanalID)
        {
            List<EntradaPlane> entradasDelPlan = new List<EntradaPlane>();

            try
            {
                entradasDelPlan = _context.EntradaPlanes
                    .Include(e => e.FkplanSemanalNavigation)
                    .Include(e => e.FkdiaSemanaNavigation)
                    .Include(e => e.FktipoComidaNavigation)
                    .Include(e => e.FkrecetaNavigation)
                    .Include(e => e.FkingredienteNavigation)
                    .Where(e => e.FkplanSemanalNavigation.IdPlanSemanal == planSemanalID)
                    .ToList();

                return entradasDelPlan;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!!! -> GetEntradasPlanByPlanSemanalID exception:\n{ex.Message}");
                return entradasDelPlan;
            }

        }

        public List<EntradaPlane> GetEntradasPlanByPlanSemanalIDSmall(int? planSemanalID)
        {
            List<EntradaPlane> entradasDelPlan = new List<EntradaPlane>();

            try
            {
                entradasDelPlan = _context.EntradaPlanes
                    .Include(r => r.FktipoComidaNavigation)
                    .Where(e => e.FkplanSemanalNavigation.IdPlanSemanal == planSemanalID)
                    .ToList();

                return entradasDelPlan;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!!! -> GetEntradasPlanByPlanSemanalID exception:\n{ex.Message}");
                return entradasDelPlan;
            }

        }

        public List<EntradaPlane> GetEntradasPlanSinRecetaByPlanSemanalID(int? planSemanalID)
        {
            List<EntradaPlane> entradasVaciasDelPlan = new List<EntradaPlane>();

            try
            {
                entradasVaciasDelPlan = GetEntradasPlanByPlanSemanalID(planSemanalID)
                    .Where(e => e.FkrecetaNavigation == null)
                    .ToList();

                return entradasVaciasDelPlan;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!!! -> GetEntradasPlanSinRecetaByPlanSemanalID exception:\n{ex.Message}");
                return entradasVaciasDelPlan;
            }

        }

        public List<EntradaPlane> GetRecetasUsadas(int? planSemanalID, int? diaSemanaID)
        {
            List<EntradaPlane> entradasDia = new List<EntradaPlane>();

            try
            {
                entradasDia = GetEntradasPlanByPlanSemanalID(planSemanalID)
                    .Where(e => e.FkdiaSemana == diaSemanaID)
                    .Where(e => e.Fkreceta != null)
                    .ToList();

                // devuelve entradas con recetas null?
                return entradasDia;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!!! -> GetRecetasUsadas exception:\n{ex.Message}");
                return entradasDia;
            }

        }

        public void CreateEntradaPlan(EntradaPlane entradaPlan)
        {
            // todo - Test CreateEntradaPlan
            _context.EntradaPlanes.Add(entradaPlan);
            _context.SaveChanges();
        }

        public void UpdateEntradaPlan(EntradaPlane entradaPlanMod)
        {
            // todo - Test UpdateEntradaPlan
            EntradaPlane? entradaPlanUpdated = _context.EntradaPlanes
                .Where(entrada => entrada.IdEntradaPlan
                == entradaPlanMod.IdEntradaPlan)
                .FirstOrDefault();

            if (entradaPlanUpdated != null)
                _context.Entry(entradaPlanUpdated)
                    .CurrentValues.SetValues(entradaPlanMod);

            _context.SaveChanges();
        }

        public void DeleteEntradaPlan(EntradaPlane entradaPlanToRemove)
        {
            // todo - Test DeleteEntradaPlan
            EntradaPlane? entradaPlanRemoved = _context.EntradaPlanes
                .Where(entrada => entrada.IdEntradaPlan
                == entradaPlanToRemove.IdEntradaPlan)
                .FirstOrDefault();

            if (entradaPlanRemoved != null)
                _context.Remove(entradaPlanRemoved);

            _context.SaveChanges();
        }

        public bool AsignarRecetaASlot(int idPlanSemanal, int idDiaSemana, int idTipoComida, int idReceta)
        {
            // ¿YA EXISTE ESA RECETA EN ESE SLOT?
            bool recetaYaAsignada = _context.EntradaPlanes.Any(e =>
                e.FkplanSemanal == idPlanSemanal &&
                e.FkdiaSemana == idDiaSemana &&
                e.FktipoComida == idTipoComida &&
                e.Fkreceta == idReceta);

            if (recetaYaAsignada)
            {
                return false; // ❌ NO se ha añadido
            }

            // REUTILIZAR HUECO VACÍO
            var entradaVacia = _context.EntradaPlanes.FirstOrDefault(e =>
                e.FkplanSemanal == idPlanSemanal &&
                e.FkdiaSemana == idDiaSemana &&
                e.FktipoComida == idTipoComida &&
                e.Fkreceta == null);

            if (entradaVacia != null)
            {
                entradaVacia.Fkreceta = idReceta;
                _context.SaveChanges();
                return true; // ✅ añadida
            }

            // CREAR NUEVA ENTRADA
            var nueva = new EntradaPlane
            {
                FkplanSemanal = idPlanSemanal,
                FkdiaSemana = idDiaSemana,
                FktipoComida = idTipoComida,
                Fkreceta = idReceta
            };

            _context.EntradaPlanes.Add(nueva);
            _context.SaveChanges();
            return true;
        }


        public void QuitarRecetaDeEntrada(int idEntradaPlan)
        {
            var entrada = _context.EntradaPlanes.FirstOrDefault(e => e.IdEntradaPlan == idEntradaPlan);
            if (entrada == null) return;

            // opción segura: dejar la entrada “vacía” para reutilizarla luego
            entrada.Fkreceta = null;
            _context.SaveChanges();
        }

    }
}
