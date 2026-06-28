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
    public partial class crearcuenta : Form
    {
        // Propiedades para acceder a los textos desde fuera de forma segura

        public string Nombre { get { return txt_nombre.Text; } set { txt_nombre.Text = value; } }
        public string Apellido { get { return txt_apellido.Text; } set { txt_apellido.Text = value; } }
        public string Correo { get { return txt_correo.Text; } set { txt_correo.Text = value; } }
        public string Telefono { get { return txt_tele.Text; } set { txt_tele.Text = value; } }
        public string Contrasenia { get { return txt_contra.Text; } set { txt_contra.Text = value; } }
        public DateTime FechaNacimiento { get { return dtp_fechanaci.Value; } set { dtp_fechanaci.Value = value; } }

        public int IdRolUsuario { get; set; }

        public bool AbiertoDesdeAdmin { get; set; } = false;

        // Variables para manejar el modo edición
        public bool EsModoEdicion { get; set; } = false;
        public string CorreoOriginal { get; set; }
        public bool EsModoAdmin { get; set; } = false;
        public crearcuenta()
        {
            InitializeComponent();
        }


        private void crearcuenta_Load(object sender, EventArgs e)
        {
            
            List<Rol> listaRoles = new List<Rol>()
    {
        new Rol { Id = 1, Nombre = "Administrador" },
        new Rol { Id = 2, Nombre = "Cliente" }
    };
            cmbRol.DataSource = listaRoles;
            cmbRol.DisplayMember = "Nombre";
            cmbRol.ValueMember = "Id";

            if (EsModoEdicion)
            {
                btn_registrarse.Text = "Actualizar";
            }
            else
            {
                btn_registrarse.Text = "Registrarse";
            }

            bool mostrarRoles = EsModoAdmin || EsModoEdicion;

            cmbRol.Visible = mostrarRoles;
            lblRol.Visible = mostrarRoles;


            // 3. Si estamos editando, seleccionamos el rol actual
            if (EsModoEdicion)
            {
                cmbRol.SelectedValue = IdRolUsuario;
            }
            // Dentro de tu lógica de guardado (cuando el usuario presiona el botón)
           
        }

        private void btn_registrarse_Click(object sender, EventArgs e)
        {
            int rolFinal;
            if (EsModoAdmin || EsModoEdicion)
            {
                rolFinal = (int)cmbRol.SelectedValue;
            }
            else
            {
                rolFinal = 2; // Rol de cliente por defecto
            }

            try
            {
                Conexion objConexion = new Conexion();
                using (DB2Connection conn = objConexion.GetConnection())
                {
                    conn.Open();
                    string query;

                    // Definición de la consulta según el modo
                    if (EsModoEdicion)
                    {
                        query = @"UPDATE Usuario SET nombre=@nom, apellido=@ape, correo=@corr, 
                          telefono=@tel, fecha_nacimiento=@fecha, contrasenia=@pass, ID_ROL=@rol 
                          WHERE correo = @correoOriginal";
                    }
                    else
                    {
                        query = @"INSERT INTO Usuario (nombre, apellido, correo, telefono, fecha_nacimiento, contrasenia, id_rol) 
                          VALUES (@nom, @ape, @corr, @tel, @fecha, @pass, @rol)";
                    }

                    using (DB2Command cmd = new DB2Command(query, conn))
                    {
                        // Asignación de parámetros
                        cmd.Parameters.Add("@nom", DB2Type.VarChar).Value = txt_nombre.Text;
                        cmd.Parameters.Add("@ape", DB2Type.VarChar).Value = txt_apellido.Text;
                        cmd.Parameters.Add("@corr", DB2Type.VarChar).Value = txt_correo.Text;
                        cmd.Parameters.Add("@tel", DB2Type.VarChar).Value = txt_tele.Text;
                        cmd.Parameters.Add("@fecha", DB2Type.Date).Value = dtp_fechanaci.Value;
                        cmd.Parameters.Add("@pass", DB2Type.VarChar).Value = txt_contra.Text;
                        cmd.Parameters.Add("@rol", DB2Type.Integer).Value = rolFinal;

                        // Si estamos en modo edición, debemos pasar el correo original para el WHERE
                        if (EsModoEdicion)
                        {
                            cmd.Parameters.Add("@correoOriginal", DB2Type.VarChar).Value = CorreoOriginal;
                        }

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(EsModoEdicion ? "Usuario actualizado correctamente." : "Usuario registrado correctamente.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en la base de datos: " + ex.Message);
            }

        }
        public class Rol
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
        }

        private void btn_regresar_Click(object sender, EventArgs e)
        {
            if (AbiertoDesdeAdmin)
            {
                // Solo cierra el formulario, volviendo al FormAdmin
                this.Close();
            }
            else
            {
                // Lógica original para usuarios normales
                Carteleras formcarte = new Carteleras();
                formcarte.Show();
                this.Close();
            }

        }
    }
}

