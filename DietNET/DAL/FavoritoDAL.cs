using DietNET.Models;
using Microsoft.EntityFrameworkCore;

public class FavoritoDAL
{
    private readonly DietNetContext _context;

    public FavoritoDAL(DietNetContext context)
    {
        _context = context;
    }

    public bool EsFavorita(int idUsuario, int idReceta)
    {
        return _context.UsuarioRecetaFavoritas
            .Any(f => f.FkidUsuario == idUsuario && f.FkidReceta == idReceta);
    }

    public void AgregarFavorito(int idUsuario, int idReceta)
    {
        if (EsFavorita(idUsuario, idReceta))
            return;

        var fav = new UsuarioRecetaFavorita
        {
            FkidUsuario = idUsuario,
            FkidReceta = idReceta,
            FechaAgregado = DateOnly.FromDateTime(DateTime.Now)
        };

        _context.UsuarioRecetaFavoritas.Add(fav);
        _context.SaveChanges();
    }

    public void EliminarFavorito(int idUsuario, int idReceta)
    {
        var existente = _context.UsuarioRecetaFavoritas
            .FirstOrDefault(f => f.FkidUsuario == idUsuario && f.FkidReceta == idReceta);

        if (existente == null)
            return;

        _context.UsuarioRecetaFavoritas.Remove(existente);
        _context.SaveChanges();
    }

    public bool EliminarFavoritoByIdReceta(int idReceta)
    {
        var favoritos = _context.UsuarioRecetaFavoritas
            .Where(f => f.FkidReceta == idReceta)
            .ToList();

        if (!favoritos.Any())
            return false;

        _context.UsuarioRecetaFavoritas.RemoveRange(favoritos);
        _context.SaveChanges();

        return true;
    }

    public bool Favorito(int idUsuario, int idReceta)
    {
        var existente = _context.UsuarioRecetaFavoritas
            .FirstOrDefault(f => f.FkidUsuario == idUsuario && f.FkidReceta == idReceta);

        if (existente == null)
        {
            _context.UsuarioRecetaFavoritas.Add(new UsuarioRecetaFavorita
            {
                FkidUsuario = idUsuario,
                FkidReceta = idReceta,
                FechaAgregado = DateOnly.FromDateTime(DateTime.Now)
            });

            _context.SaveChanges();
            return true;
        }

        _context.UsuarioRecetaFavoritas.Remove(existente);
        _context.SaveChanges();
        return false;
    }

    public List<Receta> GetFavoritasByUsuario(int? idUsuario)
    {
        if (idUsuario == null)
            return new List<Receta>();

        var recetas = _context.UsuarioRecetaFavoritas
            .Where(f => f.FkidUsuario == idUsuario)
            .Include(f => f.FkidRecetaNavigation)
                .ThenInclude(r => r.RecetaTipoComida)
                    .ThenInclude(rc => rc.FkidTipoComidaNavigation)
            .Include(f => f.FkidRecetaNavigation)
                .ThenInclude(r => r.FkidUsuarioNavigation)
            .Select(f => f.FkidRecetaNavigation)
            .ToList();

        var likesPorReceta = _context.UsuarioRecetaFavoritas
            .GroupBy(f => f.FkidReceta)
            .Select(g => new { RecetaId = g.Key, Total = g.Count() })
            .ToDictionary(x => x.RecetaId, x => x.Total);

        foreach (var receta in recetas)
        {
            receta.MeGusta = likesPorReceta.TryGetValue(receta.IdReceta, out int total)
                ? total
                : 0;
        }

        return recetas;
    }

    public int GetTotalMeGustaRecibidos(int idUsuario)
    {
        return _context.UsuarioRecetaFavoritas
            .Count(f => f.FkidRecetaNavigation.FkidUsuario == idUsuario);
    }
}

