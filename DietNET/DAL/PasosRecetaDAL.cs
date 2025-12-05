using DietNET.Models;

namespace DietNET.DAL
{
    public class PasosRecetaDAL
    {
        private readonly DietNetContext _context;

        public PasosRecetaDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<PasoReceta> GetAllPasosRecetas()
        {
            // todo - Test GetAllPasosRecetas
            return _context.PasoRecetas.ToList();
        }

        public PasoReceta GetPasosRecetaById(int idPasosReceta)
        {
            // todo - Test 
            PasoReceta? pasosReceta = _context.PasoRecetas.Find(idPasosReceta);

            return pasosReceta;
        }

        public void CreatePasosReceta(PasoReceta pasosReceta)
        {
            // todo - Test CreatePasosReceta
            _context.PasoRecetas.Add(pasosReceta);
            _context.SaveChanges();
        }

        public void UpdatePasosReceta(PasoReceta PasosRecetaMod)
        {
            // todo - Test UpdatePasosReceta
            PasoReceta? PasosRecetaUpdated = _context.PasoRecetas.Where(
                pasosReceta => pasosReceta.IdPasosReceta == PasosRecetaMod.IdPasosReceta).FirstOrDefault();

            if (PasosRecetaUpdated != null)
                _context.Entry(PasosRecetaUpdated).CurrentValues.SetValues(PasosRecetaMod);

            _context.SaveChanges();
        }

        public void DeletePasosReceta(PasoReceta PasosRecetaToRemove)
        {
            // todo - Test DeletePasosReceta
            PasoReceta? pasosRecetaRemoved = _context.PasoRecetas.Where(
                pasosReceta => pasosReceta.IdPasosReceta == PasosRecetaToRemove.IdPasosReceta).FirstOrDefault();

            if (pasosRecetaRemoved != null)
                _context.Remove(pasosRecetaRemoved);

            _context.SaveChanges();
        }
    }
}
