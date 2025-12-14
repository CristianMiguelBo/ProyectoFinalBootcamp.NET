using DietNET.Models;
using Microsoft.EntityFrameworkCore;

namespace DietNET.DAL
{
    public class RecetaTipoComidasDAL
    {
        private readonly DietNetContext _context;

        public RecetaTipoComidasDAL(DietNetContext context)
        {
            _context = context;
        }

        public void CreateRecetaTipoComida(RecetaTipoComida rtc, bool save = true)
        {
            _context.RecetaTipoComidas.Add(rtc);
            if (save) _context.SaveChanges();
        }

        public async Task CreateRecetaTipoComidaAsync(RecetaTipoComida rtc, bool save = true)
        {
            await _context.RecetaTipoComidas.AddAsync(rtc);
            if (save) await _context.SaveChangesAsync();
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();

        public List<RecetaTipoComida> GetRecetaTipoComidasByRecetaId(int recetaid)
        {
            var recetaTipoComidas = _context.RecetaTipoComidas
                .Where(ri =>
                ri.FkidReceta
                == recetaid)
                .ToList();
            return recetaTipoComidas;
        }

        public bool DeleteRecetaTipoComidasByRecetaId(int recetaid)
        {
            // todo - Test DeletePasosReceta
            List<RecetaTipoComida> recetaTipoComidaRemoved = _context.RecetaTipoComidas
                .Where(ri =>
                ri.FkidReceta
                == recetaid)
                .ToList();

            if (recetaTipoComidaRemoved != null)
            {
                foreach (RecetaTipoComida recetaTipoComida in recetaTipoComidaRemoved)
                {
                    _context.Remove(recetaTipoComida);
                }

                _context.SaveChanges();
                return true;
            }

            return false;
        }
    }
}
