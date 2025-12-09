using DietNET.Models;
using Microsoft.EntityFrameworkCore;

namespace DietNET.DAL
{
    public class CategoriaIngredientesDAL
    {
        private readonly DietNetContext _context;

        public CategoriaIngredientesDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<CategoriaIngrediente> GetAllCategoriaIngrediente()
        {
            // todo - Test GetAllCategoriaIngrediente
            return _context.CategoriaIngredientes
                .Include(c => c.CategoriaIngredienteRestricciones)
                    .ThenInclude(ci => ci.FkidRestriccionNavigation)
                .Include(c => c.IngredienteCategoriaIngredientes)
                    .ThenInclude(ici => ici.FkidIngredienteNavigation)
                .ToList();
        }

        public CategoriaIngrediente GetCategoriaIngredienteById(int idCategoriaIngrediente)
        {
            // todo - Test GetCategoriaIngredienteById
            CategoriaIngrediente? categoriaIngrediente = _context.CategoriaIngredientes
                .Include(c => c.CategoriaIngredienteRestricciones)
                    .ThenInclude(ci => ci.FkidRestriccionNavigation)
                .Include(c => c.IngredienteCategoriaIngredientes)
                    .ThenInclude(ici => ici.FkidIngredienteNavigation)
                .FirstOrDefault(c => c.IdCategoriaIngredientes == idCategoriaIngrediente);

            return categoriaIngrediente;
        }

        public void CreateCategoriaIngrediente(CategoriaIngrediente categoriaIngrediente)
        {
            // todo - Test CreateCategoriaIngrediente
            _context.CategoriaIngredientes.Add(categoriaIngrediente);
            _context.SaveChanges();
        }

        public void UpdateCategoriaIngrediente(CategoriaIngrediente categoriaIngredienteMod)
        {
            // todo - Test UpdateCategoriaIngrediente
            CategoriaIngrediente? categoriaIngredienteUpdated = _context.CategoriaIngredientes
                .Where(c => c.IdCategoriaIngredientes
                == categoriaIngredienteMod.IdCategoriaIngredientes)
                .FirstOrDefault();

            if (categoriaIngredienteUpdated != null)
                _context.Entry(categoriaIngredienteUpdated)
                    .CurrentValues.SetValues(categoriaIngredienteMod);

            _context.SaveChanges();
        }

        public void DeleteCategoriaIngrediente(CategoriaIngrediente categoriaIngredienteToRemove)
        {
            // todo - Test DeleteCategoriaIngrediente
            CategoriaIngrediente? categoriaIngredienteRemoved = _context.CategoriaIngredientes
                .Where(c => c.IdCategoriaIngredientes
                == categoriaIngredienteToRemove.IdCategoriaIngredientes)
                .FirstOrDefault();

            if (categoriaIngredienteRemoved != null)
                _context.Remove(categoriaIngredienteRemoved);

            _context.SaveChanges();
        }
    }
}
