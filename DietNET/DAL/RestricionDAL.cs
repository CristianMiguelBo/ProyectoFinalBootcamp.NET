using DietNET.Models;
using Microsoft.EntityFrameworkCore;


namespace DietNET.DAL
{
    public class RestricionDAL
    {

        private readonly DietNetContext _context;

        public RestricionDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<Restriccione> GetAllRestriccion()
        {
            // todo - Test GetAllRestriccion
            return _context.Restricciones
                .Include(r => r.UsuarioRestricciones)
                    .ThenInclude(ur => ur.FkidUsuarioNavigation)
                .Include(r => r.CategoriaIngredienteRestricciones)
                    .ThenInclude(ur => ur.FkidCategoriaIngredienteNavigation)
                .ToList();
        }

        public Restriccione GetRestriccionById(int idRestriccion)
        {
            // todo - Test GetRestriccionById
            Restriccione? Restriccion = _context.Restricciones
                .Include(r => r.UsuarioRestricciones)
                    .ThenInclude(ur => ur.FkidUsuarioNavigation)
                .Include(r => r.CategoriaIngredienteRestricciones)
                    .ThenInclude(ur => ur.FkidCategoriaIngredienteNavigation)
                .FirstOrDefault(r => r.IdRestriccion == idRestriccion);

            return Restriccion;
        }

        public void CreateRestriccion(Restriccione Restriccion)
        {
            // todo - Test CreateRestriccion
            _context.Restricciones.Add(Restriccion);
            _context.SaveChanges();
        }

        public void UpdateRestriccion(Restriccione RestriccionMod)
        {
            // todo - Test UpdateRestriccion
            Restriccione? RestriccionUpdated = _context.Restricciones
                .Where(r => r.IdRestriccion
                == RestriccionMod.IdRestriccion)
                .FirstOrDefault();

            if (RestriccionUpdated != null)
                _context.Entry(RestriccionUpdated)
                    .CurrentValues.SetValues(RestriccionMod);

            _context.SaveChanges();
        }

        public void DeleteRestriccion(Restriccione RestriccionToRemove)
        {
            // todo - Test DeleteRestriccion
            Restriccione? RestriccionRemoved = _context.Restricciones
                .Where(r => r.IdRestriccion
                == RestriccionToRemove.IdRestriccion)
                .FirstOrDefault();

            if (RestriccionRemoved != null)
                _context.Remove(RestriccionRemoved);

            _context.SaveChanges();

        }
    }
}
