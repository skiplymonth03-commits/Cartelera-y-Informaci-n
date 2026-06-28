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
    public partial class IniciarSesion : Form
    {
        private Login_jeje _carteleraOriginal;

        public IniciarSesion(Login_jeje cartelera)
        {
            InitializeComponent();
            txt_contrasena.MaxLength = 255;
            _carteleraOriginal = cartelera;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txt_contrasena.UseSystemPasswordChar == true)
            {
                txt_contrasena.UseSystemPasswordChar = false;
                Mostrar.Text = "Ocultar";
            }
            else
            {
                txt_contrasena.UseSystemPasswordChar = true;
                Mostrar.Text = "Mostrar";
            }
        }

        private void IniciarSesion_Load(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_contrasena_TextChanged(object sender, EventArgs e)
        {
        }

        private void login_Click(object sender, EventArgs e)
        {
            string correoInput = txt_correo.Text.Trim();
            string contrasenaInput = txt_contrasena.Text.Trim();

            string patron = @"^[^@\s]+@(gmail\.com|[^@\s]+\.(com|edu\.gt|com\.gt|gt))$";

            if (!System.Text.RegularExpressions.Regex.IsMatch(correoInput, patron))
            {
                MessageBox.Show("Por favor, ingresa un correo válido.", "Formato Incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_correo.Focus();
                return;
            }

            Conexion conexion = new Conexion();
            try
            {
                conexion.Open();
                string query = "SELECT * FROM Usuario WHERE TRIM(correo) = @user AND TRIM(contrasenia) = @pass";

                using (DB2Command cmd = new DB2Command(query, conexion.GetConnection()))
                {
                    cmd.Parameters.Add(new DB2Parameter("@user", DB2Type.VarChar) { Value = correoInput });
                    cmd.Parameters.Add(new DB2Parameter("@pass", DB2Type.VarChar) { Value = contrasenaInput });

                    using (DB2DataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int idRol = Convert.ToInt32(reader["id_rol"]);
                            reader.Close();

                            string conslR = "SELECT rol_usuario FROM Rol WHERE id_rol = " + idRol;
                            using (DB2Command Cmdr = new DB2Command(conslR, conexion.GetConnection()))
                            {
                                string nombreRol = Cmdr.ExecuteScalar().ToString().Trim();

                                // Guarda dinámicamente el nombre de cualquier usuario logueado
                                Sesion.NombreUsuario = correoInput.Split('@')[0];
                                Sesion.EstaLogueado = true;

                                if (nombreRol == "Admin")
                                {
                                    Sesion.IdRol = 1;

                                    FormAdmin formAdmin = new FormAdmin();
                                    formAdmin.Show();

                                    this.Hide();

                                    if (_carteleraOriginal != null)
                                    {
                                        _carteleraOriginal.Hide();
                                    }

                                    this.Close();
                                    return;
                                }
                                else if (nombreRol == "Usuario" || nombreRol == "Usuario")
                                {
                                    Sesion.IdRol = 2;

                                    MessageBox.Show("Bienvenido, " + Sesion.NombreUsuario);

                                    if (_carteleraOriginal != null)
                                    {
                                        _carteleraOriginal.ActualizarBotonSesion();
                                    }

                                    this.Close();
                                    return;
                                }
                                else
                                {
                                    MessageBox.Show("El rol asignado no cuenta con una interfaz configurada.");
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Usuario o contraseña incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conexion.Close();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RecuperarPassword formRecuperar = new RecuperarPassword();
            formRecuperar.ShowDialog(); // ShowDialog detiene el login hasta que cierren la recuperación
        }
    }
    
}