namespace DietNET.Tools
{
    public class LunesHelper
    {
        public static DateOnly GetLunes(DateTime date)
        {
            DateTime lunesDateTime = date.AddDays(-1 * (date.DayOfWeek - DayOfWeek.Monday)).Date;

            DateOnly lunes = DateOnly.Parse(lunesDateTime.ToString("yyyy-MM-dd"));

            return lunes;
        }
    }
}
