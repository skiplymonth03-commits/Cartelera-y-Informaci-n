using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IBM.Data.DB2;

namespace Cartelera_y_Información
{
    public partial class FormAdmin : Form
    {
        private bool yaCargado = false;

        public FormAdmin()
        {
            if (Application.OpenForms["FormAdmin"] != null)
            {
                this.Load += (s, e) => this.Close();
                return;
            }

            InitializeComponent();
        }

        private void CargarUsuarios()
        {
            Conexion conexion = new Conexion();
            try
            {
                conexion.Open();
                string query = "SELECT id_usuario, nombre, correo, telefono, fecha_registro, id_rol FROM Usuario";
                DB2DataAdapter da = new DB2DataAdapter(query, conexion.GetConnection());
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios: " + ex.Message);
            }
            finally
            {
                conexion.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            if (!Sesion.EstaLogueado || Sesion.IdRol != 1)
            {
                MessageBox.Show("Acceso restringido. Inicia sesión como administrador.");
                this.Close();
                return;
            }

            if (!yaCargado)
            {
                yaCargado = true;
                CargarUsuarios();
            }
        }

        private void btn_cerrarsesion_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("¿Seguro que deseas cerrar la sesión?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                // 2. Limpiamos los datos globales de la sesión usando tu método estático
                Sesion.CerrarSesion();

                // 3. Buscamos en la memoria la ventana de la cartelera que se quedó oculta (.Hide())
                Carteleras carteleraPrincipal = (Carteleras)Application.OpenForms["Carteleras"];

                if (carteleraPrincipal != null)
                {
                    // Buscamos el botón 'btnAccionUsuario' dentro de la cartelera y lo regresamos a "Login"
                    Control[] controles = carteleraPrincipal.Controls.Find("btnAccionUsuario", true);
                    if (controles.Length > 0 && controles[0] is Button)
                    {
                        ((Button)controles[0]).Text = "Login";
                    }

                    // Volvemos a mostrar la cartelera en la pantalla, exactamente donde estaba
                    carteleraPrincipal.Show();
                }
                else
                {
                    // Si por algún motivo no la encuentra en memoria, creamos una nueva limpia
                    Carteleras nuevaCartelera = new Carteleras();
                    nuevaCartelera.Show();
                }

                // 4. Cerramos por completo este panel de administración sin tumbar la aplicación
                this.Close();
            }
        }

        private void btn_cargarusuario_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                con.Open();

                // 2. Definimos la consulta
                string query = "SELECT id_usuario, nombre, correo, Telefono, fecha_registro, id_rol FROM Usuario";

                // 3. Usamos un DataAdapter para llenar un DataTable
                using (DB2DataAdapter adapter = new DB2DataAdapter(query, con.GetConnection()))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // 4. Asignamos el resultado al DataGridView
                    // Cambia 'dataGridView1' por el nombre real de tu control
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista de usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }

        private void btn_nuevousuario_Click(object sender, EventArgs e)
        {
            crearcuenta frm = new crearcuenta();

            // Le avisamos al formulario que es una acción desde el Administrador
            frm.AbiertoDesdeAdmin = true;

            // Como es un usuario nuevo, EsModoEdicion es false (por defecto)
            frm.EsModoEdicion = false;

            frm.ShowDialog();

            // Al cerrar la ventana, recargamos la tabla para ver el nuevo usuario
            CargarUsuarios();
            // Aquí es donde activas el modo especial para el Admin
            
        }

        private void btn_eliminarusuario_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // 2. Pedimos confirmación
                DialogResult confirmacion = MessageBox.Show("¿Estás seguro de eliminar este usuario? Esta acción no se puede deshacer.",
                                                            "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmacion == DialogResult.Yes)
                {
                    // 3. Obtenemos el ID de la columna 'ID_USUARIO' de la fila seleccionada
                    string idUsuario = dataGridView1.SelectedRows[0].Cells["ID_USUARIO"].Value.ToString();

                    // 4. Ejecutamos el DELETE
                    Conexion conexion = new Conexion();
                    try
                    {
                        conexion.Open();
                        string query = "DELETE FROM Usuario WHERE ID_USUARIO = @id";

                        using (DB2Command cmd = new DB2Command(query, conexion.GetConnection()))
                        {
                            cmd.Parameters.Add(new DB2Parameter("@id", DB2Type.Integer) { Value = idUsuario });
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Usuario eliminado correctamente.");

                        // 5. Recargamos la tabla para ver los cambios
                        CargarUsuarios();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar el usuario: " + ex.Message);
                    }
                    finally
                    {
                        conexion.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una fila completa en la tabla para eliminar.");
            }

        }

        private void btn_editarusuario_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dataGridView1.SelectedRows[0];
                crearcuenta frm = new crearcuenta();

               
                frm.Nombre = fila.Cells[1].Value.ToString();
                frm.Correo = fila.Cells[2].Value.ToString();
                frm.Telefono = fila.Cells[3].Value.ToString();

                frm.AbiertoDesdeAdmin = true;

                frm.EsModoEdicion = true;
                frm.CorreoOriginal = fila.Cells[2].Value.ToString(); 
                frm.ShowDialog();
                CargarUsuarios();
            }
        }
    }
}
