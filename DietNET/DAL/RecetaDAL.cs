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
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(tc => tc.FkidTipoComidaNavigation)
                .Include(r => r.FkidDificultadNavigation)
                .Include(r => r.RecetaIngredientes)
                    .ThenInclude(ri => ri.FkidIngredienteNavigation)
                .ToList();

            // ➤ Asigna el total de favoritos (MeGusta) a cada receta
            foreach (var receta in recetas)
            {
                receta.MeGusta = _context.UsuarioRecetaFavoritas
                    .Count(f => f.FkidReceta == receta.IdReceta);
            }

            return recetas;
        }

        public List<Receta> GetAllRecetaSmall()
        {
            var recetas = _context.Recetas
                .ToList();
            return recetas;
        }

        public Receta GetRecetaByIdSmall(int idReceta)
        {
            var receta = _context.Recetas
                .FirstOrDefault(r => r.IdReceta == idReceta);
            return receta;
        }

        public Receta GetRecetaById(int? idReceta)
        {
            var receta = _context.Recetas
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(tc => tc.FkidTipoComidaNavigation)
                .Include(r => r.FkidUsuarioNavigation)
                .Include(r => r.RecetaIngredientes)
                    .ThenInclude(ri => ri.FkidIngredienteNavigation)
                .Include(r => r.RecetaIngredientes)
                    .ThenInclude(ri => ri.FkidUnidadNavigation)
                .Include(r => r.PasoReceta)
                .FirstOrDefault(r => r.IdReceta == idReceta);

            if (receta == null)
                return null;

            // ➤ Asignar total de MeGusta (favoritos)
            receta.MeGusta = _context.UsuarioRecetaFavoritas
                .Count(f => f.FkidReceta == receta.IdReceta);

            return receta;
        }

        public Receta GetRecetaByIdUsuarioTitulo(int? IdUsuario, string titulo)
        {
            var recetaEncontrada = _context.Recetas
                .Where(r => r.FkidUsuario == IdUsuario &&
                            r.Titulo == titulo)
                .FirstOrDefault();

            return recetaEncontrada;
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

            var recetas = recetasQuery.ToList();

            // Asignar total de MeGusta real
            foreach (var r in recetas)
            {
                r.MeGusta = _context.UsuarioRecetaFavoritas
                    .Count(f => f.FkidReceta == r.IdReceta);
            }

            return recetas;
        }
        public List<Receta> GetRecetasFiltradas(string busqueda, int[] categorias)
        {
            var query = _context.Recetas
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(rt => rt.FkidTipoComidaNavigation)
                .Include(r => r.FkidUsuarioNavigation)
                .AsQueryable();

            if (!string.IsNullOrEmpty(busqueda))
            {
                query = query.Where(r => r.Titulo.Contains(busqueda) ||
                                         r.Descripcion.Contains(busqueda));
            }

            if (categorias != null && categorias.Length > 0)
            {
                query = query.Where(r => r.RecetaTipoComida
                    .Any(rt => categorias.Contains(rt.FkidTipoComida)));
            }

            var recetas = query.ToList();

            // Asignar el total de favoritos real
            foreach (var r in recetas)
            {
                r.MeGusta = _context.UsuarioRecetaFavoritas
                    .Count(f => f.FkidReceta == r.IdReceta);
            }

            return recetas;
        }

        public List<Receta> RecetasByUserID(int? userId)
        {
            var recetas = _context.Recetas
            .Where(r => r.FkidUsuario == userId)
            .Include(r => r.RecetaTipoComida)
                .ThenInclude(rt => rt.FkidTipoComidaNavigation)
            .Include(r => r.RecetaIngredientes)
                .ThenInclude(ri => ri.FkidIngredienteNavigation)
            .Include(r => r.RecetaIngredientes)
                .ThenInclude(ri => ri.FkidUnidadNavigation)
            .Include(r => r.PasoReceta)
            .Include(r => r.UsuarioRecetaFavorita)
            .ToList();

            // ➤ Asigna el total de favoritos (MeGusta) a cada receta
            foreach (var receta in recetas)
            {
                receta.MeGusta = _context.UsuarioRecetaFavoritas
                    .Count(f => f.FkidReceta == receta.IdReceta);
            }

            return recetas;
        }

        public void CreateReceta(Receta receta, bool save = true)
        {
            _context.Recetas.Add(receta);
            if (save) // no guarda cambios si save == false
                _context.SaveChanges();
        }

        public async Task CreateRecetaAsync(Receta receta, bool save = true)
        {
            await _context.Recetas.AddAsync(receta);
            if (save)
                await _context.SaveChangesAsync();
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();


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

        public bool DeleteRecetaById(int idReceta)
        {
            // todo - Test DeleteReceta
            Receta? recetaToRemove = _context.Recetas
                .Where(r =>
                r.IdReceta == idReceta)
                .FirstOrDefault();

            if (recetaToRemove != null)
            {
                _context.Remove(recetaToRemove);
                _context.SaveChanges();

                return true;

            }

            return false;
        }

    }
}
