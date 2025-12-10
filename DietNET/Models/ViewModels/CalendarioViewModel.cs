namespace DietNET.Models.ViewModels
{
    public class CalendarioViewModel
    {
        public DateOnly? PrimerDia { get; set; }
        public DateOnly? UltimoDia { get; set; }

        public string Mes { get; set; }
        public List<EntradaPlane> entradasPlan { get; set; }
        public List<EntradaPlane> entradasPlanSemanaActual { get; set; }
        public List<PlanSemanal> planesSemanales { get; set; }
        public PlanSemanal planSemanalActual { get; set; }

    }
}
