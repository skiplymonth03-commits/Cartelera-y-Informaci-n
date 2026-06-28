using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using IBM.Data.DB2;
using System.Windows.Forms;

namespace Cartelera_y_Información
{
    public static class Sesion
    {
        public static string NombreUsuario { get; set; } = "";
        public static bool EstaLogueado { get; set; } = false;

        // AGREGA ESTA LÍNEA PARA QUE EL SISTEMA RECONOZCA EL ROL
        public static int IdRol { get; set; } = 0;

        public static void CerrarSesion()
        {
            NombreUsuario = "";
            EstaLogueado = false;
            IdRol = 0; // También reseteamos el rol al cerrar
        }
    }
}
