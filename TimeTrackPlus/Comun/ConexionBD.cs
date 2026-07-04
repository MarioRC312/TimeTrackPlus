using System.Configuration;
using Microsoft.Data.SqlClient;

namespace TimeTrackPlus.Comun
{
    /// <summary>
    /// Único punto de la aplicación que sabe cómo se abre una conexión.
    /// Si el día de mañana cambia el proveedor o la cadena de conexión,
    /// solo se toca este archivo.
    /// </summary>
    public static class ConexionBD
    {
        private static readonly string _cadenaConexion =
            ConfigurationManager.ConnectionStrings["TimeTrackDB"].ConnectionString;

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }
    }
}
