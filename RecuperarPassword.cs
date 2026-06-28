using IBM.Data.DB2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cartelera_y_Información
{
    public partial class RecuperarPassword : Form
    {
        public RecuperarPassword()
        {
            InitializeComponent();
        }

        private void btn_regresar_Click(object sender, EventArgs e)
        {
            this.Close(); // Regresa al Login
        }

        private void btn_recuperar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_correo.Text) ||
                string.IsNullOrWhiteSpace(txt_tele.Text) ||
                string.IsNullOrWhiteSpace(txt_nuevacontra.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos.");
                return;
            }

            try
            {
                Conexion objConexion = new Conexion();
                using (DB2Connection conn = objConexion.GetConnection())
                {
                    conn.Open();

                    // 2. Verificar si el usuario existe con ese correo Y teléfono
                    string queryVerificar = "SELECT COUNT(*) FROM ADMIN.USUARIO WHERE CORREO = @corr AND TELEFONO = @tel";

                    using (DB2Command cmdVerificar = new DB2Command(queryVerificar, conn))
                    {
                        cmdVerificar.Parameters.Add("@corr", DB2Type.VarChar).Value = txt_correo.Text;
                        cmdVerificar.Parameters.Add("@tel", DB2Type.VarChar).Value = txt_tele.Text;

                        int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                        if (existe > 0)
                        {
                            // 3. Si existe, procedemos a actualizar la contraseña
                            string queryUpdate = "UPDATE ADMIN.USUARIO SET CONTRASENIA = @pass WHERE CORREO = @corr";
                            using (DB2Command cmdUpdate = new DB2Command(queryUpdate, conn))
                            {
                                cmdUpdate.Parameters.Add("@pass", DB2Type.VarChar).Value = txt_nuevacontra.Text;
                                cmdUpdate.Parameters.Add("@corr", DB2Type.VarChar).Value = txt_correo.Text;
                                cmdUpdate.ExecuteNonQuery();
                            }

                            MessageBox.Show("Contraseña actualizada correctamente.");
                            this.Close(); // Cerramos y volvemos al login
                        }
                        else
                        {
                            MessageBox.Show("Los datos ingresados no coinciden con ninguna cuenta.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message);
            }
        
    }
    }
}
