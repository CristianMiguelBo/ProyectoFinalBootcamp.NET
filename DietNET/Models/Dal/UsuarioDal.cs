using Microsoft.Data.SqlClient;
using DietNET.Dal;

namespace DietNET.Models.Dal
{

    public class UsuarioDal
    {
        DbConnect DbConnect = new DbConnect();
        public Usuario GetUsuarioLogin(string userName, string pwd)
        {
            string query = "SELECT * FROM Usuario WHERE UserName = @UserName AND Pwd = @Pwd";
            DbConnect.Open();

            using (SqlCommand command = new SqlCommand(query, DbConnect.Dbconexion))
            { 
                command.Parameters.AddWithValue("@UserName", userName);
                command.Parameters.AddWithValue("@Pwd", pwd);
            using (SqlDataReader records = command.ExecuteReader())
            {
                    if (records.Read())
                    {
                        // Si encuentra un registro, crea y devuelve un objeto Usuario
                        return new Usuario
                        {
                            IdUsuario = (int)records["IdUsuario"],
                            UserName = (string)records["UserName"],
                            Pwd = (string)records["Pwd"],
                            Apellido = (string)records["Apellido"],
                            Email = records["Email"] as string,
                            FechaNacimiento = records["FechaNacimiento"] as DateTime?,
                            Telefono = records["Telefono"] as string,
                            Direccion = records["Direccion"] as string,
                            Ciudad = records["Ciudad"] as string,
                            Estado = records["Estado"] as string,
                            CodigoPostal = records["CodigoPostal"] as string,
                            FechaRegistro = (DateTime)records["FechaRegistro"],
                            Activo = (bool)records["Activo"]
                        };
                    }
                }
            }
            // Si no encuentra el usuario o ocurre un error, devuelve null
            return null;
        }
        public Usuario CreateUsuario(string userName, string pwd)
        {
            string query = @"
        INSERT INTO Usuario (UserName, Pwd)
        VALUES (@UserName, @Pwd);";

            DbConnect.Open();

            using (SqlCommand command = new SqlCommand(query, DbConnect.Dbconexion))
            {
                command.Parameters.AddWithValue("@UserName", userName);
                command.Parameters.AddWithValue("@Pwd", pwd);

                // Ejecutar el INSERT y obtener el ID
                object result = command.ExecuteScalar();

                if (result != null)
                {
                    // Crear objeto Usuario con el ID generado
                    Usuario usuario = new Usuario()
                    {
                        UserName = userName,
                        Pwd = pwd,
                        // Campos que no llenas quedan en null o valores por defecto
                        FechaRegistro = DateTime.Now,
                        Activo = true
                    };

                    return usuario;
                }

            }

            // si algo falla, devolver null
            return null;
        }


    }
}
