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
    public partial class Interstellar : Form
    {
        public Interstellar()
        {
            InitializeComponent();
        }

        private void BTNVolver_Click(object sender, EventArgs e)
        {
            Carteleras carteleras = new Carteleras();
            carteleras.Show();
            this.Hide();
        }
    }
}
