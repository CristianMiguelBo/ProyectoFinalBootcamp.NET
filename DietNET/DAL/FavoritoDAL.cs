using DietNET.Models;
using Microsoft.EntityFrameworkCore;

namespace DietNET.DAL
{
    public class FavoritoDAL
    {
        private readonly DietNetContext _context;

        public FavoritoDAL(DietNetContext context)
        {
            _context = context;
        }

        // Obtener si una receta es favorita
        public bool EsFavorita(int idUsuario, int idReceta)
        {
            return _context.UsuarioRecetaFavoritas
                .Any(f => f.FkidUsuario == idUsuario && f.FkidReceta == idReceta);
        }

        // Añadir a favoritas
        public void AgregarFavorito(int idUsuario, int idReceta)
        {
            var fav = new UsuarioRecetaFavorita
            {
                FkidUsuario = idUsuario,
                FkidReceta = idReceta,
                FechaAgregado = DateOnly.FromDateTime(DateTime.Now)
            };

            _context.UsuarioRecetaFavoritas.Add(fav);
            _context.SaveChanges();
        }

        // Eliminar favorita
        public void EliminarFavorito(int idUsuario, int idReceta)
        {
            var existente = _context.UsuarioRecetaFavoritas
                .FirstOrDefault(f => f.FkidUsuario == idUsuario && f.FkidReceta == idReceta);

            if (existente != null)
            {
                _context.UsuarioRecetaFavoritas.Remove(existente);
                _context.SaveChanges();
            }
        }

        // Eliminar favorita por IdReceta
        public bool EliminarFavoritoByIdReceta(int idReceta)
        {
            // todo - Test DeletePasosReceta
            List<UsuarioRecetaFavorita> usuarioRecetaFavoritaRemoved = _context.UsuarioRecetaFavoritas
                .Where(ri =>
                ri.FkidReceta
                == idReceta)
                .ToList();

            if (usuarioRecetaFavoritaRemoved != null)
            {
                foreach (UsuarioRecetaFavorita urf in usuarioRecetaFavoritaRemoved)
                {
                    _context.Remove(urf);
                }

                _context.SaveChanges();
                return true;
            }

            return false;
        }

        public bool Favorito(int idUsuario, int idReceta)
        {
            var existente = _context.UsuarioRecetaFavoritas
                .FirstOrDefault(f => f.FkidUsuario == idUsuario && f.FkidReceta == idReceta);

            if (existente == null)
            {
                AgregarFavorito(idUsuario, idReceta);
                return true;
            }
            else
            {
                EliminarFavorito(idUsuario, idReceta);
                return false;
            }
        }

        public List<Receta> GetFavoritasByUsuario(int? idUsuario)
        {
            var recetas = _context.UsuarioRecetaFavoritas
                .Where(f => f.FkidUsuario == idUsuario)
                .Include(f => f.FkidRecetaNavigation)
                    .ThenInclude(r => r.RecetaTipoComida)
                        .ThenInclude(rc => rc.FkidTipoComidaNavigation)
                .Include(f => f.FkidRecetaNavigation)
                    .ThenInclude(r => r.FkidUsuarioNavigation)
                .Select(f => f.FkidRecetaNavigation)
                .ToList();

            foreach (var receta in recetas)
            {
                receta.MeGusta = _context.UsuarioRecetaFavoritas
                    .Count(f => f.FkidReceta == receta.IdReceta);
            }
            return recetas;
        }

        public int GetTotalMeGustaRecibidos(int idUsuario)
        {
            return _context.UsuarioRecetaFavoritas
                .Count(f => f.FkidRecetaNavigation.FkidUsuario == idUsuario);
        }

    }
}

