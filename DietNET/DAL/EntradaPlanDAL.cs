using DietNET.Models;

namespace DietNET.DAL
{
    public class EntradaPlanDAL
    {

        private readonly DietNetContext _context;

        public EntradaPlanDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<EntradaPlane> GetAllEntradaPlanes()
        {
            // todo - Test GetAllEntradaPlanes
            return _context.EntradaPlanes.ToList();
        }

        public EntradaPlane GetEntradaPlanById(int idEntradaPlan)
        {
            // todo - Test GetEntradaPlanById
            EntradaPlane? entradaPlan = _context.EntradaPlanes.Find(idEntradaPlan);

            return entradaPlan;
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
            EntradaPlane? EntradaPlanUpdated = _context.EntradaPlanes.Where(
                entrada => entrada.IdEntradaPlan == entradaPlanMod.IdEntradaPlan).FirstOrDefault();

            if (EntradaPlanUpdated != null)
                _context.Entry(EntradaPlanUpdated).CurrentValues.SetValues(entradaPlanMod);

            _context.SaveChanges();
        }

        public void DeleteEntradaPlan(EntradaPlane entradaPlanToRemove)
        {
            // todo - Test DeleteEntradaPlan
            EntradaPlane? EntradaPlanRemoved = _context.EntradaPlanes.Where(
                entrada => entrada.IdEntradaPlan == entradaPlanToRemove.IdEntradaPlan).FirstOrDefault();

            if (EntradaPlanRemoved != null)
                _context.Remove(EntradaPlanRemoved);

            _context.SaveChanges();
        }


    }
}
