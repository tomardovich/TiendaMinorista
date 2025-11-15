using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TiendaMinorista.Vistas
{
    public partial class FormMenuPrincipal : Form
    {
        public FormMenuPrincipal()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormModulo1 form = new FormModulo1(); // formulario contenedor del módulo 1
            form.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormVentas form = new FormVentas(); // módulo 2
            form.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormReportes form = new FormReportes(); // módulo 3
            form.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit(); // cierra toda la aplicación
        }
    }
}
