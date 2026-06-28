using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IBM.Data.DB2;
using System.Windows.Forms;


namespace Cartelera_y_Información
{
    internal class Conexion
    {

        private string miStringConexion = "DATABASE=CINEMA";
        private DB2Connection conexion;

        public Conexion()
        {
            conexion = new DB2Connection(miStringConexion);
        }

        //Abrir conexión
        public void Open()
        {
            if (conexion.State == System.Data.ConnectionState.Closed)
            {
                conexion.Open();
            }
        }

        //Cerrar conexión
        public void Close()
        {
            if (conexion.State == System.Data.ConnectionState.Open)
            {
                conexion.Close();
            }
        }

        //metodo para obtener la conexión 100% rial no fake no fake
        public DB2Connection GetConnection()
        {
            return conexion;
        }

        //TryConnection
        public void TryConnection()
        {
            try
            {
                conexion.Open();
                MessageBox.Show("Versión del servidor: " + conexion.ServerVersion + Environment.NewLine + "Base de Datos: " + conexion.Database.ToString());
                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
            finally
            {
                Close();
            }
        }

    }
}
