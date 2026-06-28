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
    public partial class Carteleras : Form
    {
        public Carteleras()
        {
            InitializeComponent();
        }

        private void PBPelicula1_MouseEnter(object sender, EventArgs e)
        {
            PPelicula1.Visible = true;
            PBPelicula1.Visible = false;
        }

        private void PPelicula1_MouseEnter(object sender, EventArgs e)
        {
            PPelicula1.Visible = true;
            PPelicula1.Visible = false;
        }

        private void PPelicula1_MouseLeave(object sender, EventArgs e)
        {
            PPelicula1.Visible = false;
            PBPelicula1.Visible = true;
        }

        private void BTNPelicula1_Click(object sender, EventArgs e)
        {
            Backrooms backrooms = new Backrooms();
            backrooms.Show();
            this.Hide();
        }

        private void PBPelicula2_MouseEnter(object sender, EventArgs e)
        {
            PPelicula2.Visible = true;
            PBPelicula2.Visible = false;
        }

        private void PPelicula2_MouseEnter(object sender, EventArgs e)
        {
            PPelicula2.Visible = true;
            PBPelicula2.Visible = false;
        }

        private void PPelicula2_MouseLeave(object sender, EventArgs e)
        {
            PPelicula2.Visible = false;
            PBPelicula2.Visible = true;
        }

        private void BTNPelicula2_Click(object sender, EventArgs e)
        {
            ProyectHM proyecthm = new ProyectHM();
            proyecthm.Show();
            this.Hide();
        }

        private void PBPelicula3_MouseEnter(object sender, EventArgs e)
        {
            PPelicula3.Visible = true;
            PBPelicula3.Visible = false;
        }

        private void PPelicula3_MouseEnter(object sender, EventArgs e)
        {
            PPelicula3.Visible = true;
            PBPelicula3.Visible = false;
        }

        private void PPelicula3_MouseLeave(object sender, EventArgs e)
        {
            PPelicula3.Visible = false;
            PBPelicula3.Visible = true;
        }

        private void BTNPelicula3_Click(object sender, EventArgs e)
        {
            Interstellar interstellar = new Interstellar();
            interstellar.Show();
            this.Hide();
        }

        private void PBPelicula4_MouseEnter(object sender, EventArgs e)
        {
            PPelicula4.Visible = true;
            PBPelicula4.Visible = false;
        }

        private void PPelicula4_MouseEnter(object sender, EventArgs e)
        {
            PPelicula4.Visible = true;
            PBPelicula4.Visible = false;
        }

        private void PPelicula4_MouseLeave(object sender, EventArgs e)
        {
            PPelicula4.Visible = false;
            PBPelicula4.Visible = true;
        }

        private void BTNPelicula4_Click(object sender, EventArgs e)
        {
            Flow flow = new Flow();
            flow.Show();
            this.Hide();
        }

        private void PBPelicula5_MouseEnter(object sender, EventArgs e)
        {
            PPelicula5.Visible = true;
            PBPelicula5.Visible = false;
        }

        private void PPelicula5_MouseEnter(object sender, EventArgs e)
        {
            PPelicula5.Visible = true;
            PBPelicula5.Visible = false;
        }

        private void PPelicula5_MouseLeave(object sender, EventArgs e)
        {
            PPelicula5.Visible = false;
            PBPelicula5.Visible = true;
        }

        private void BTNPelicula5_Click(object sender, EventArgs e)
        {
            GatoB gatoB = new GatoB();
            gatoB.Show();
            this.Hide();
        }

        private void PBPelicula6_MouseEnter(object sender, EventArgs e)
        {
            PPelicula6.Visible = true;
            PBPelicula6.Visible = false;
        }

        private void PPelicula6_MouseEnter(object sender, EventArgs e)
        {
            PPelicula6.Visible = true;
            PBPelicula6.Visible = false;
        }

        private void PPelicula6_MouseLeave(object sender, EventArgs e)
        {
            PPelicula6.Visible = false;
            PBPelicula6.Visible = true;
        }

        private void BTNPelicula6_Click(object sender, EventArgs e)
        {
            ComoED comoED = new ComoED();
            comoED.Show();
            this.Hide();
        }

        private void Carteleras_Load(object sender, EventArgs e)
        {
            if (Sesion.EstaLogueado)
            {
                // Si ya inició sesión, cambiamos el texto y le damos la funcionalidad de cerrar
                btnAccionUsuario.Text = "Hola, " + Sesion.NombreUsuario;
                // Opcional: podrías cambiarle el color para diferenciarlo
            }
            else
            {
                // Si no, se queda como estaba
                btnAccionUsuario.Text = "Login";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (Sesion.EstaLogueado)
            {
                // 1. Lógica de cerrar sesión
                DialogResult res = MessageBox.Show("¿Deseas cerrar tu sesión?", "Cerrar sesión", MessageBoxButtons.YesNo);
                if (res == DialogResult.Yes)
                {
                    Sesion.CerrarSesion();
                    btnAccionUsuario.Text = "Login";
                    MessageBox.Show("Sesión cerrada.");
                }
            }
            else
            {
                // 2. Abrimos el login
                using (Login_jeje ventana = new Login_jeje())
                {
                    ventana.ShowDialog(this);
                }

                // 3. AQUÍ ES DONDE PONES EL CÓDIGO QUE PREGUNTAS:
                if (Sesion.EstaLogueado)
                {
                    btnAccionUsuario.Text = "Hola, " + Sesion.NombreUsuario;

                    if (Sesion.IdRol == 1)
                    {
                        FormAdmin ventanaAdmin = new FormAdmin();
                        ventanaAdmin.Show();
                        this.Hide(); // <--- ESTO ES LO QUE TE FALTA. Oculta el formulario actual (Cartelera)
                    }
                    else
                    {
                        // Si es cliente, ya estás en Carteleras, no necesitas hacer nada aquí.
                    }
                   
                }
            }
        }
        
        

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
