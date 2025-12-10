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

        public List<EntradaPlane> GetAllEntradasPlanByUserID(int? userID)
        {
            List<EntradaPlane> allEntradas = GetAllEntradaPlanes();

            if (!allEntradas.IsNullOrEmpty())
            {
                return allEntradas.Where(e =>
                    e.FkplanSemanalNavigation.FkidUsuario == userID)
                    .ToList();
            }

            throw new NotImplementedException();
        }

        public List<EntradaPlane> GetAllEntradasPlanByDateAndUserID(DateOnly date, int? userID)
        {
            List<EntradaPlane> allUserEntradas = GetAllEntradasPlanByUserID(userID);

            if (!allUserEntradas.IsNullOrEmpty())
            {
                return allUserEntradas.Where(e =>
                    e.FkplanSemanalNavigation.InicioSemana == date)
                    .ToList();
            }

            throw new NotImplementedException();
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


    }
}
