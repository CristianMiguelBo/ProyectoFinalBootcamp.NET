using DietNET.Models;
using Microsoft.EntityFrameworkCore;

namespace DietNET.DAL
{
    public class DiaSemanaDAL
    {
        private readonly DietNetContext _context;

        public DiaSemanaDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<DiaSemana> GetAllDiasSemana()
        {
            // todo - Test GetAllDiasSemana
            return _context.DiaSemanas.ToList();
        }

        public DiaSemana GetDiaSemanaById(int idDiaSemana)
        {
            // todo - Test GetDiaSemanaById
            DiaSemana? diaSemana = _context.DiaSemanas
                .FirstOrDefault(d => d.IdDiaSemana == idDiaSemana);

            return diaSemana;
        }

        public void CreateDiaSemana(DiaSemana diaSemana)
        {
            // todo - Test CreateDiaSemana
            _context.DiaSemanas.Add(diaSemana);
            _context.SaveChanges();
        }

        public void UpdateDiaSemana(DiaSemana DiaSemanaMod)
        {
            // todo - Test UpdateDiaSemana
            DiaSemana? DiaSemanaUpdated = _context.DiaSemanas
                .Where(d =>
                d.IdDiaSemana == DiaSemanaMod.IdDiaSemana)
                .FirstOrDefault();

            if (DiaSemanaUpdated != null)
                _context.Entry(DiaSemanaUpdated)
                    .CurrentValues.SetValues(DiaSemanaMod);

            _context.SaveChanges();
        }

        public void DeleteDiaSemana(DiaSemana DiaSemanaToRemove)
        {
            // todo - Test DeleteDiaSemana
            DiaSemana? DiaSEmanaRemoved = _context.DiaSemanas
                .Where(d =>
                d.IdDiaSemana == DiaSemanaToRemove.IdDiaSemana)
                .FirstOrDefault();

            if (DiaSEmanaRemoved != null)
                _context.Remove(DiaSEmanaRemoved);

            _context.SaveChanges();
        }
    }
}
