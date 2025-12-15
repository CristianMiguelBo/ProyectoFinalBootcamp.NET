using DietNET.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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

        public PlanSemanal GetPlanSemanalById(int? idPlanSemanal)
        {
            // todo - Test GetPlanSemanalById
            //PlanSemanal? planSemanal = _context.PlanSemanals.Find(idPlanSemanal);

            PlanSemanal? planSemanal = _context.PlanSemanals
                .Include(p => p.FkidUsuarioNavigation)
                .FirstOrDefault();

            return planSemanal;
        }

        public PlanSemanal? GetPlanSemanalByDate(DateOnly date, int? userID)
        {
            if (userID == null) return null;

            return _context.PlanSemanals
                .Include(p => p.FkidUsuarioNavigation)
                .FirstOrDefault(p => p.FkidUsuario == userID && p.InicioSemana == date);
        }

        public List<PlanSemanal> GetAllPlanesSemanalesByUserID(int? userID)
        {
            if (userID == null) return new List<PlanSemanal>();

            return _context.PlanSemanals
                .Include(p => p.FkidUsuarioNavigation)
                .Where(p => p.FkidUsuario == userID)
                .ToList();
        }

        public int CreatePlanSemanal(PlanSemanal planSemanal)
        {
            _context.PlanSemanals.Add(planSemanal);
            return _context.SaveChanges();
        }

        public void UpdatePlanSemanal(PlanSemanal planSemanalMod)
        {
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
