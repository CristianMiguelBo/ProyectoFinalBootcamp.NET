using DietNET.Models;
using Microsoft.EntityFrameworkCore;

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
            return _context.PasoRecetas
                .Include(p => p.FkidRecetaNavigation)
                .ToList();
        }

        public PasoReceta GetPasosRecetaById(int idPasosReceta)
        {
            // todo - Test 
            PasoReceta? pasosReceta = _context.PasoRecetas
                .Include(p => p.FkidRecetaNavigation)
                .FirstOrDefault(p => p.IdPasosReceta == idPasosReceta);

            return pasosReceta;
        }

        public List<PasoReceta> GetPasosRecetaByIdReceta(int idReceta)
        {
            // todo - Test 
            List<PasoReceta> pasosReceta = _context.PasoRecetas
                .Where(ps =>
                    ps.FkidReceta == idReceta)
                .Select(ps => new PasoReceta
                {
                    IdPasosReceta = ps.IdPasosReceta,
                    FkidReceta = ps.FkidReceta,
                    Paso = ps.Paso,
                    DescripcionPaso = ps.DescripcionPaso
                })
                .ToList();

            return pasosReceta;
        }

        public void CreatePasosReceta(PasoReceta paso, bool save = true)
        {
            _context.PasoRecetas.Add(paso);
            if (save) _context.SaveChanges();
        }

        public async Task CreatePasosRecetaAsync(PasoReceta paso, bool save = true)
        {
            await _context.PasoRecetas.AddAsync(paso);
            if (save) await _context.SaveChangesAsync();
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();


        public void UpdatePasosReceta(PasoReceta PasosRecetaMod)
        {
            // todo - Test UpdatePasosReceta
            PasoReceta? PasosRecetaUpdated = _context.PasoRecetas
                .Where(pasosReceta =>
                pasosReceta.IdPasosReceta
                == PasosRecetaMod.IdPasosReceta)
                .FirstOrDefault();

            if (PasosRecetaUpdated != null)
                _context.Entry(PasosRecetaUpdated)
                    .CurrentValues.SetValues(PasosRecetaMod);

            _context.SaveChanges();
        }

        public void DeletePasosReceta(PasoReceta PasosRecetaToRemove)
        {
            // todo - Test DeletePasosReceta
            PasoReceta? pasosRecetaRemoved = _context.PasoRecetas
                .Where(pasosReceta =>
                pasosReceta.IdPasosReceta
                == PasosRecetaToRemove.IdPasosReceta)
                .FirstOrDefault();

            if (pasosRecetaRemoved != null)
                _context.Remove(pasosRecetaRemoved);

            _context.SaveChanges();
        }
        public bool DeletePasosRecetaByRecetaId(int recetaid)
        {
            // todo - Test DeletePasosReceta
            List<PasoReceta> pasosRecetaRemoved = _context.PasoRecetas
                .Where(pasosReceta =>
                pasosReceta.FkidReceta
                == recetaid)
                .ToList();

            if (pasosRecetaRemoved != null)
            {
                foreach(PasoReceta paso in pasosRecetaRemoved)
                {
                    _context.Remove(paso);
                }

                _context.SaveChanges();
                return true;
            }

            return false;
        }
    }
}
