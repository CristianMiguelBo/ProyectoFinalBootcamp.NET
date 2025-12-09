using DietNET.Models;

namespace DietNET.DAL
{
    public class DificultadDAL
    {
        private readonly DietNetContext _context;

        public DificultadDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<Dificultade> GetAllDificultades()
        {
            // todo - Test GetAllDificultades
            return _context.Dificultades.ToList();
        }

        public Dificultade GetDificultadById(int idDificultad)
        {
            // todo - Test GetDificultadById
            Dificultade? difictuldad = _context.Dificultades
                .FirstOrDefault(d => d.IdDificultad == idDificultad);

            return difictuldad;
        }

        public void CreateDificultad(Dificultade dificultad)
        {
            // todo - Test CreateDificultad
            _context.Dificultades.Add(dificultad);
            _context.SaveChanges();
        }

        public void UpdateDificultad(Dificultade dificultadMod)
        {
            // todo - Test UpdateDificultad
            Dificultade? dificultadUpdated = _context.Dificultades
                .Where(dificultad => dificultad.IdDificultad
                == dificultadMod.IdDificultad)
                .FirstOrDefault();

            if (dificultadUpdated != null)
                _context.Entry(dificultadUpdated)
                    .CurrentValues.SetValues(dificultadMod);

            _context.SaveChanges();
        }

        public void DeleteDificultad(Dificultade dificultadToRemove)
        {
            // todo - Test DeleteDificultad
            Dificultade? dificultadRemoved = _context.Dificultades
                .Where(d =>
                d.IdDificultad == dificultadToRemove.IdDificultad)
                .FirstOrDefault();

            if (dificultadRemoved != null)
                _context.Remove(dificultadRemoved);

            _context.SaveChanges();
        }
    }
}
