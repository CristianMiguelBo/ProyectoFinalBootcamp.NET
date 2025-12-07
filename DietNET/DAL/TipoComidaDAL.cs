using DietNET.Models;
using Microsoft.EntityFrameworkCore;

namespace DietNET.DAL
{
    public class TipoComidaDAL
    {

        private readonly DietNetContext _context;

        public TipoComidaDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<TipoComida> GetAllTipoComida()
        {
            // todo - Test GetAllTipoComida

            return _context.TipoComidas
                .Include(t => t.RecetaTipoComida)
                    .ThenInclude(rt => rt.FkidRecetaNavigation)
                .Include(t => t.EntradaPlanes)
                .ToList();
        }

        public TipoComida GetTipoComidaById(int idTipoComida)
        {
            // todo - Test GetTipoComidaById
            TipoComida? tipoComida = _context.TipoComidas
                .Include(t => t.RecetaTipoComida)
                    .ThenInclude(rt => rt.FkidRecetaNavigation)
                .Include(t => t.EntradaPlanes)
                .FirstOrDefault(t => t.IdTipoComida == idTipoComida);

            return tipoComida;
        }

        public void CreateTipoComida(TipoComida tipoComida)
        {
            // todo - Test CreateTipoComida
            _context.TipoComidas.Add(tipoComida);
            _context.SaveChanges();
        }

        public void UpdateTipoComida(TipoComida tipoComidaMod)
        {
            // todo - Test UpdateTipoComida
            TipoComida? tipoComidaUpdated = _context.TipoComidas
                .Where(t => t.IdTipoComida
                == tipoComidaMod.IdTipoComida)
                .FirstOrDefault();

            if (tipoComidaUpdated != null)
                _context.Entry(tipoComidaUpdated)
                    .CurrentValues.SetValues(tipoComidaMod);

            _context.SaveChanges();
        }

        public void DeleteTipoComida(TipoComida tipoComidaToRemove)
        {
            // todo - Test DeleteTipoComida
            TipoComida? tipoComidaRemoved = _context.TipoComidas
                .Where(t => t.IdTipoComida
                == tipoComidaToRemove.IdTipoComida)
                .FirstOrDefault();

            if (tipoComidaRemoved != null)
                _context.Remove(tipoComidaRemoved);

            _context.SaveChanges();
        }
    }
}
