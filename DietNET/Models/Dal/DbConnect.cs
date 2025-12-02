using Microsoft.Data.SqlClient;
namespace DietNET.Dal
{
    public class DbConnect
    {

        public SqlConnection Dbconexion { get; }
        string connectionString = "Data Source=46.183.118.102,54321;" +
                                      "Initial Catalog=SergiLogin;" +
                                      "User ID=sa;" +
                                      "Password=Sql#123456789;" +
                                      "TrustServerCertificate = true;";
        public DbConnect()
        {
            Dbconexion = new SqlConnection(connectionString);
        }

        public void Open()
        {
            try
            {
                Dbconexion.Open();
            }
            catch (Exception)
            {
            }
        }

        public void Close()
        {
            try
            {
                Dbconexion.Close();
            }
            catch (Exception)
            {
            }
        }
    }

}
