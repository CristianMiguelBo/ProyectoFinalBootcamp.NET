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

        public void CreateRecetasIngredientes(RecetaIngrediente ri, bool save = true)
        {
            _context.RecetaIngredientes.Add(ri);
            if (save) _context.SaveChanges();
        }

        public async Task CreateRecetasIngredientesAsync(RecetaIngrediente ri, bool save = true)
        {
            await _context.RecetaIngredientes.AddAsync(ri);
            if (save) await _context.SaveChangesAsync();
        }
        public Task SaveChangesAsync() => _context.SaveChangesAsync();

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

        public List<RecetaIngrediente> GetRecetaIngredientesByRecetaId(int recetaId)
        {
            var recetaIngredientes = _context.RecetaIngredientes
                .Where(ri => ri.FkidReceta == recetaId)
                .Select(ri => new RecetaIngrediente
                {
                    IdRecetasIngredientes = ri.IdRecetasIngredientes,
                    FkidReceta = ri.FkidReceta,
                    FkidIngrediente = ri.FkidIngrediente,
                    Cantidad = ri.Cantidad,
                    FkidUnidad = ri.FkidUnidad
                })
                .ToList();

            return recetaIngredientes;
        }

        public List<RecetaIngrediente> GetRecetaIngredienteByIdPlanSemanal(int IdPlanSemanal)
        {
            return _context.EntradaPlanes
            .Where(e => e.FkplanSemanal == IdPlanSemanal)
            .Include(e => e.FkrecetaNavigation)
                .ThenInclude(r => r.RecetaIngredientes)
                    .ThenInclude(ri => ri.FkidUnidadNavigation)
            .Include(e => e.FkingredienteNavigation)
            .SelectMany(e => e.FkrecetaNavigation.RecetaIngredientes.Select(
                ri => new RecetaIngrediente
                {
                    FkidIngrediente = ri.FkidIngrediente,
                    Cantidad = ri.Cantidad,
                    FkidUnidad = ri.FkidUnidad
                }))
            .ToList();
        }
    }
}
