using DietNET.Models;
using Microsoft.EntityFrameworkCore;

namespace DietNET.DAL
{
    public class AlergenoDAL
    {
        private readonly DietNetContext _context;

        public AlergenoDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<Alergeno> GetAllAlergeno()
        {
            // todo - Test GetAllAlergeno
            return _context.Alergenos
                .Include(a => a.UsuarioAlergenos)
                    .ThenInclude(ua => ua.FkidUsuarioNavigation)
                .Include(a => a.AlergenoIngredientes)
                    .ThenInclude(ai => ai.FkidIngredienteNavigation)
                .ToList();
        }

        public Alergeno GetAlergenoById(int idAlergeno)
        {
            // todo - Test GetAlergenoById
            Alergeno? alergeno = _context.Alergenos
                .Include(a => a.UsuarioAlergenos)
                    .ThenInclude(ua => ua.FkidUsuarioNavigation)
                .Include(a => a.AlergenoIngredientes)
                    .ThenInclude(ai => ai.FkidIngredienteNavigation)
                .FirstOrDefault(a => a.IdAlergeno == idAlergeno);

            return alergeno;
        }

        public void CreateAlergeno(Alergeno alergeno)
        {
            // todo - Test CreateAlergeno
            _context.Alergenos.Add(alergeno);
            _context.SaveChanges();
        }

        public void UpdateAlergeno(Alergeno alergenoMod)
        {
            // todo - Test UpdateAlergeno
            Alergeno? alergenoUpdated = _context.Alergenos
                .Where(a => a.IdAlergeno
                == alergenoMod.IdAlergeno)
                .FirstOrDefault();

            if (alergenoUpdated != null)
                _context.Entry(alergenoUpdated)
                    .CurrentValues.SetValues(alergenoMod);

            _context.SaveChanges();
        }

        public void DeleteAlergeno(Alergeno alergenoToRemove)
        {
            // todo - Test DeleteAlergeno
            Alergeno? alergenoRemoved = _context.Alergenos
                .Where(a => a.IdAlergeno
                == alergenoToRemove.IdAlergeno)
                .FirstOrDefault();

            if (alergenoRemoved != null)
                _context.Remove(alergenoRemoved);

            _context.SaveChanges();
        }
    }
}
}
