using DietNET.Models;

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
            return _context.Ingredientes.ToList();
        }

        public Ingrediente GetIngredienteById(int idIngrediente)
        {
            // todo - Test GetIngredienteById
            Ingrediente? ingrediente = _context.Ingredientes.Find(idIngrediente);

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
            Ingrediente? ingredienteUpdated = _context.Ingredientes.Where(
                AAA => AAA.IdIngredientes == ingredienteMod.IdIngredientes).FirstOrDefault();

            if (ingredienteUpdated != null)
                _context.Entry(ingredienteUpdated).CurrentValues.SetValues(ingredienteMod);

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
