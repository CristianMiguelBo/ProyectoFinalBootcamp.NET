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
            return _context.Recetas
                .Include(r => r.FkidUsuarioNavigation)                        // ← NECESARIO
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(tc => tc.FkidTipoComidaNavigation)
                .ToList();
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
        public List<Receta> GetRecetasFiltradas(string busqueda, int[] categorias)
        {
            var query = _context.Recetas
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(rt => rt.FkidTipoComidaNavigation)
                .Include(r => r.FkidUsuarioNavigation)
                .AsQueryable();

            // Filtro por texto
            if (!string.IsNullOrEmpty(busqueda))
            {
                query = query.Where(r => r.Titulo.Contains(busqueda) ||
                                         r.Descripcion.Contains(busqueda));
            }

            // Filtro por categorías (TipoComida)
            if (categorias != null && categorias.Length > 0)
            {
                query = query.Where(r =>
                    r.RecetaTipoComida.Any(rt => categorias.Contains(rt.FkidTipoComida)));
            }

            return query.ToList();
        }

    }
}
