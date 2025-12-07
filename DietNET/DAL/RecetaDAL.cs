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
                // comentad si no funciona
                .Include(r => r.FkidDificultadNavigation)
                .Include(r => r.RecetaIngredientes)
                    .ThenInclude(ri => ri.FkidIngredienteNavigation)
                // hasta aqui
                .ToList();
        }

        public Receta GetRecetaById(int idReceta)
        {
            // todo - test GetRecetaById 
            //Receta? receta = _context.Recetas.Find(idReceta);

            Receta? receta = _context.Recetas
                .Include(r => r.FkidUsuarioNavigation)
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(tc => tc.FkidTipoComidaNavigation)
                // comentad si no funciona
                .Include(r => r.FkidDificultadNavigation)
                .Include(r => r.RecetaIngredientes)
                    .ThenInclude(ri => ri.FkidIngredienteNavigation)
                // hasta aqui
                .FirstOrDefault(r => r.IdReceta == idReceta);

            return receta;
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
                query = query.Where(r => r.RecetaTipoComida
                    .Any(rt => categorias.Contains(rt.FkidTipoComida)));
            }

            return query.ToList();
        }

        public void CreateReceta(Receta receta)
        {
            // todo - Test CreateReceta
            _context.Recetas.Add(receta);
            _context.SaveChanges();
        }

        public void UpdateReceta(Receta recetaMod)
        {
            // todo - Test UpdateReceta
            Receta? recetaUpdated = _context.Recetas
                .Where(r => r.IdReceta == recetaMod.IdReceta)
                .FirstOrDefault();

            if (recetaUpdated != null)
                _context.Entry(recetaUpdated)
                    .CurrentValues.SetValues(recetaMod);

            _context.SaveChanges();
        }

        public void DeleteReceta(Receta receta)
        {
            // todo - Test DeleteReceta
            Receta? recetaToRemove = _context.Recetas
                .Where(r =>
                r.IdReceta == receta.IdReceta)
                .FirstOrDefault();

            if (recetaToRemove != null)
                _context.Remove(recetaToRemove);

            _context.SaveChanges();
        }

    }
}
