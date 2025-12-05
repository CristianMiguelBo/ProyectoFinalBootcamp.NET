using DietNET.Models;
using Microsoft.EntityFrameworkCore;

namespace DietNET.DAL
{
    public class RecetaDAL
    {
        private readonly DietNetContext _context;

        public RecetaDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<Receta> GetAllReceta()
        {
            var recetas = _context.Recetas
    .Include(r => r.FkidUsuarioNavigation)
    .ToList();
            return recetas;
        }

        public List<Receta> GetRecetaByName(string nombre)
        {

            var recetasQuery = _context.Recetas
       .Include(r => r.FkidUsuarioNavigation)
       .Include(r => r.RecetaTipoComida)
           .ThenInclude(rt => rt.FkidTipoComidaNavigation)
       .AsQueryable();

            if (!string.IsNullOrEmpty(nombre))
            {
                recetasQuery = recetasQuery.Where(r =>
                    r.Titulo.Contains(nombre) ||
                    r.Descripcion.Contains(nombre));
            }
            return recetasQuery.ToList();
        }
    }
}
