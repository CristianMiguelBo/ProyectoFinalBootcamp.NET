using DietNET.Models;
using Microsoft.EntityFrameworkCore;

namespace DietNET.DAL
{
    public class RecetaTipoComidasDAL
    {
        private readonly DietNetContext _context;

        public RecetaTipoComidasDAL(DietNetContext context)
        {
            _context = context;
        }

        public void CreateRecetaTipoComida(RecetaTipoComida recetaTipoComida)
        {
            // todo - Test CreateRecetasIngredientes
            _context.RecetaTipoComidas.Add(recetaTipoComida);
            _context.SaveChanges();
        }

        public bool DeleteRecetaTipoComidasByRecetaId(int recetaid)
        {
            // todo - Test DeletePasosReceta
            List<RecetaTipoComida> recetaTipoComidaRemoved = _context.RecetaTipoComidas
                .Where(ri =>
                ri.FkidReceta
                == recetaid)
                .ToList();

            if (recetaTipoComidaRemoved != null)
            {
                foreach (RecetaTipoComida recetaTipoComida in recetaTipoComidaRemoved)
                {
                    _context.Remove(recetaTipoComida);
                }

                _context.SaveChanges();
                return true;
            }

            return false;
        }
    }
}
