using Microsoft.Data.SqlClient;
using DietNET.Dal;

namespace DietNET.Models.Dal
{

    public class UsuarioDal
    {
        DbConnect DbConnect = new DbConnect();

        public Usuario GetUsuarioLogin(string email, string pwd)
        {
            string query = "SELECT NombreCompleto, PasswordHash, PasswordSalt, Email FROM Usuario WHERE Email = @Email";

            DbConnect.Open();

            using (SqlCommand command = new SqlCommand(query, DbConnect.Dbconexion))
            {
                command.Parameters.AddWithValue("@Email", email);

                using (SqlDataReader records = command.ExecuteReader())
                {
                    if (records.Read())
                    {
                        var passwordHash = (byte[])records["PasswordHash"];
                        var passwordSalt = (byte[])records["PasswordSalt"];

                        if (PasswordHelper.VerifyPasswordHash(pwd, passwordHash, passwordSalt))
                        {
                            return new Usuario
                            {
                                NombreCompleto = records["NombreCompleto"].ToString(),
                                Email = records["Email"].ToString(),
                                PasswordHash = passwordHash,
                                PasswordSalt = passwordSalt
                            };
                        }
                    }
                }
            }

            DbConnect.Close();

            return null;
        }

        public void CreateUsuario(Usuario usuario, string password)
        {
            PasswordHelper.CreatePasswordHash(password, out byte[] passwordHash, out byte[] passwordSalt);

           
                string query = @"INSERT INTO Usuario 
                                     (NombreCompleto, Email, PasswordHash, PasswordSalt)
                                     VALUES (@NombreCompleto, @Email, @PasswordHash, @PasswordSalt)";

            using (SqlCommand command = new SqlCommand(query, DbConnect.Dbconexion))
            {
                command.Parameters.AddWithValue("@NombreCompleto", usuario.NombreCompleto);
                command.Parameters.AddWithValue("@Email", usuario.Email);
                command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                command.Parameters.AddWithValue("@PasswordSalt", passwordSalt);
                DbConnect.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
