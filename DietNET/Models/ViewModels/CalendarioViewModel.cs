namespace DietNET.Models.ViewModels
{
    public class CalendarioViewModel
    {
        private string DayFormat = "dd MMM yyyy";
        public DateOnly? PrimerDia { get; set; }
        public DateOnly? UltimoDia { get; set; }
        //public DateTime aaa = DateTime.Parse
        //public DateOnly aaa = DateOnly.ParseExact((DateOnly)PrimerDia.ToString(), DayFormat);

        public List<EntradaPlane> entradasPlan { get; set; }
        public List<EntradaPlane> entradasPlanSemanaActual { get; set; }
        public List<PlanSemanal> planesSemanales { get; set; }
        public PlanSemanal planSemanalActual { get; set; }

    }
}
