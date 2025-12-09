namespace DietNET.Tools
{
    public class LunesHelper
    {
        public static DateOnly GetLunes(DateOnly date)
        {
            DateTime lunesDateTime = DateTime.Parse(date.ToString());
            DateTime lunes = lunesDateTime.AddDays(-1 * (lunesDateTime.DayOfWeek - DayOfWeek.Monday)).Date;

            //return DateOnly.Parse(lunes);
            throw new NotImplementedException();
        }
    }
}
