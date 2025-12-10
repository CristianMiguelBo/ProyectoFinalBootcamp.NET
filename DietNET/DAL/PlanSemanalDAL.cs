using DietNET.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DietNET.DAL
{
    public class PlanSemanalDAL
    {
        private readonly DietNetContext _context;

        public PlanSemanalDAL(DietNetContext context)
        {
            _context = context;
        }

        public List<PlanSemanal> GetAllPlanSemanl()
        {
            // todo - Test GetAllPlanSemana
            List<PlanSemanal>? plansSemanal = _context.PlanSemanals.
                Include(p => p.FkidUsuarioNavigation)
                .ToList();

            return plansSemanal;
        }

        public PlanSemanal GetPlanSemanalById(int idPlanSemanal)
        {
            // todo - Test GetPlanSemanalById
            //PlanSemanal? planSemanal = _context.PlanSemanals.Find(idPlanSemanal);

            PlanSemanal? planSemanal = _context.PlanSemanals
                .Include(p => p.FkidUsuarioNavigation)
                .FirstOrDefault();

            return planSemanal;
        }

        public PlanSemanal GetPlanSemanalByDate(DateOnly date, int userID)
        {
            PlanSemanal? planSemanal = _context.PlanSemanals
                .Include(p => p.FkidUsuarioNavigation)
                .FirstOrDefault(p => p.InicioSemana == date && p.FkidUsuario == userID);
            return planSemanal;
        }

        public List<PlanSemanal> GetAllEntradaPlanesByUserID(int? userID)
        {
            //List<PlanSemanal>? planesSemanal = _context.PlanSemanals
            //    .Include(p => p.FkidUsuarioNavigation)
            //    .ToList(p => p.InicioSemana == date && p.FkidUsuario == userID);
            //return planesSemanal;
            throw new NotImplementedException();
        }

        public int CreatePlanSemanal(PlanSemanal planSemanal)
        {
            // todo - Test CreatePlanSemanal
            _context.PlanSemanals.Add(planSemanal);
            return _context.SaveChanges();
        }

        public void UpdatePlanSemanal(PlanSemanal planSemanalMod)
        {
            // todo - Test UpdatePlanSemanal
            PlanSemanal? planSemanalUpdated = _context.PlanSemanals
                .Where(planSemanal =>
                planSemanal.IdPlanSemanal == planSemanalMod.IdPlanSemanal)
                .FirstOrDefault();

            if (planSemanalUpdated != null)
                _context.Entry(planSemanalUpdated)
                    .CurrentValues.SetValues(planSemanalMod);

            _context.SaveChanges();
        }

        public void DeletePlanSemanal(PlanSemanal planSemanalToRemove)
        {
            // todo - Test DeletePlanSemanal
            PlanSemanal? planSemanalRemoved = _context.PlanSemanals
                .Where(planSemanal =>
                planSemanal.IdPlanSemanal == planSemanalToRemove.IdPlanSemanal)
                .FirstOrDefault();

            if (planSemanalRemoved != null)
                _context.Remove(planSemanalRemoved);

            _context.SaveChanges();
        }

    }
}
