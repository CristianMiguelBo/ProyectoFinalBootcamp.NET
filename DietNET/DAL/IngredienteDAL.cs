using DietNET.Models;
using Microsoft.EntityFrameworkCore;

namespace DietNET.DAL
{
    public class IngredienteDAL
    {

        private readonly DietNetContext _context;

        public IngredienteDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<Ingrediente> GetAllIngredientes()
        {
            // todo - Test GetAllIngredientes
            return _context.Ingredientes
                .Include(i => i.IngredienteCategoriaIngredientes)
                    .ThenInclude(ic => ic.FkidCategoriaIngredienteNavigation)
                .Include(i => i.RecetaIngredientes)
                    .ThenInclude(ri => ri.FkidRecetaNavigation)
                .ToList();
        }

        public List<Ingrediente> GetAllIngredientesIdDesc()
        {
            // todo - Test GetAllIngredientesIdDesc
            return _context.Ingredientes
                .Select(i => new Ingrediente
                {
                    IdIngredientes = i.IdIngredientes,
                    NombreIngredientes = i.NombreIngredientes
                })
                .ToList();
        }

        public Ingrediente GetIngredienteById(int? idIngrediente)
        {
            // todo - Test GetIngredienteById
            Ingrediente? ingrediente = _context.Ingredientes
                .Include(i => i.IngredienteCategoriaIngredientes)
                    .ThenInclude(ic => ic.FkidCategoriaIngredienteNavigation)
                .Include(i => i.RecetaIngredientes)
                    .ThenInclude(ri => ri.FkidRecetaNavigation)
                .FirstOrDefault(i => i.IdIngredientes == idIngrediente);

            return ingrediente;
        }

        public void CreateIngrediente(Ingrediente ingrediente)
        {
            // todo - Test CreateIngrediente
            _context.Ingredientes.Add(ingrediente);
            _context.SaveChanges();
        }

        public void UpdateIngrediente(Ingrediente ingredienteMod)
        {
            // todo - Test UpdateIngrediente
            Ingrediente? ingredienteUpdated = _context.Ingredientes
                .Where(i => i.IdIngredientes
                == ingredienteMod.IdIngredientes)
                .FirstOrDefault();

            if (ingredienteUpdated != null)
                _context.Entry(ingredienteUpdated)
                    .CurrentValues.SetValues(ingredienteMod);

            _context.SaveChanges();
        }

        public void DeleteIngrediente(Ingrediente ingredienteToRemove)
        {
            // todo - Test DeleteIngrediente
            Ingrediente? ingredienteRemoved = _context.Ingredientes.Where(
                ingrediente => ingrediente.IdIngredientes == ingredienteToRemove.IdIngredientes).FirstOrDefault();

            if (ingredienteRemoved != null)
                _context.Remove(ingredienteRemoved);

            _context.SaveChanges();
        }

    }
}
