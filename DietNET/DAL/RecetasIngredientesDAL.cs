using DietNET.Models;
using Microsoft.EntityFrameworkCore;

namespace DietNET.DAL
{
    public class RecetasIngredientesDAL
    {
        private readonly DietNetContext _context;

        public RecetasIngredientesDAL(DietNetContext context)
        {
            _context = context;
        }

        public void CreateRecetasIngredientes(RecetaIngrediente recetaIngrediente)
        {
            // todo - Test CreateRecetasIngredientes
            _context.RecetaIngredientes.Add(recetaIngrediente);
            _context.SaveChanges();
        }


        public bool DeleteRecetaIngredienteByRecetaId(int recetaid)
        {
            // todo - Test DeletePasosReceta
            List<RecetaIngrediente> recetaIngredienteRemoved = _context.RecetaIngredientes
                .Where(ri =>
                ri.FkidReceta
                == recetaid)
                .ToList();

            if (recetaIngredienteRemoved != null)
            {
                foreach (RecetaIngrediente recetaIngrediente in recetaIngredienteRemoved)
                {
                    _context.Remove(recetaIngrediente);
                }

                _context.SaveChanges();
                return true;
            }

            return false;
        }
    }
}
