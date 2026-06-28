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
    public partial class Login_jeje : Form
    {
        public Login_jeje()
        {
            InitializeComponent();
        }

        private void Login_jeje_Load(object sender, EventArgs e)
        {
            ActualizarBotonSesion();
        }

        public void ActualizarBotonSesion()
        {
            if (Sesion.EstaLogueado)
            {
                // Si el usuario inició sesión (sea Admin o Cliente), muestra su nombre arriba
                button1.Text = "Hola, " + Sesion.NombreUsuario;
            }
            else
            {
                // Si no está logueado (o acaba de cerrar sesión), vuelve a decir "Login"
                button1.Text = "Login";
            }

            this.Refresh(); // Redibuja la interfaz de inmediato
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }

        private void Regresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!Sesion.EstaLogueado)
            {
                // Se abre la ventana flotante del Login pasándole la cartelera actual
                IniciarSesion ventana = new IniciarSesion(this);
                ventana.ShowDialog();
            }
            else
            {
                MessageBox.Show("¡Ya estás dentro de tu cuenta!");
            }
        }

        private void CONEXION_Click(object sender, EventArgs e)
        {
            Conexion conexion = new Conexion();
            conexion.TryConnection();
        }

        private void button2_Click(object sender, EventArgs e)
        { 
            crearcuenta form = new crearcuenta();
            form.ShowDialog();
        }
    }
}