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

        public List<RecetaIngredienteCompra> GetEntradasPlanByIdPlanSemanalPDF(int IdPlanSemanal)
        {
            return _context.EntradaPlanes
            .Where(e => e.FkplanSemanal == IdPlanSemanal)
            .Include(e => e.FkrecetaNavigation)
                .ThenInclude(r => r.RecetaIngredientes)
                    .ThenInclude(ri => ri.FkidUnidadNavigation)
            .Include(e => e.FkingredienteNavigation)
            .SelectMany(e => e.FkrecetaNavigation.RecetaIngredientes.Select(
                ri => new RecetaIngredienteCompra
            {
                NombreIngredientes = e.FkingredienteNavigation.NombreIngredientes,
                Cantidad = ri.Cantidad,
                DescripcionUnidad = ri.FkidUnidadNavigation.DescripcionUnidad
            }))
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
