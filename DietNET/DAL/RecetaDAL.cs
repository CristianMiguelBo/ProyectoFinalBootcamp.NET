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

        public Receta GetRecetaById(int recetaId)
        {
            // todo - GetRecetaById 
            Receta? receta = _context.Recetas.Find(recetaId);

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

        public void CreateReceta(Receta receta)
        {
            // todo - Test CreateReceta
            _context.Recetas.Add(receta);
            _context.SaveChanges();
        }

        public void UpdateReceta(Receta recetaMod)
        {
            // todo - Test UpdateReceta
            Receta? recetaUpdated = _context.Recetas.Where(r => r.IdReceta == recetaMod.IdReceta).FirstOrDefault();

            if (recetaUpdated != null)
                _context.Entry(recetaUpdated).CurrentValues.SetValues(recetaMod);

            _context.SaveChanges();
        }

        public void DeleteReceta(Receta receta)
        {
            // todo - Test DeleteUsuario
            Receta? recetaToRemove = _context.Recetas.Where(r => r.IdReceta == receta.IdReceta).FirstOrDefault();

            if (recetaToRemove != null)
                _context.Remove(recetaToRemove);

            _context.SaveChanges();
        }

    }
}
