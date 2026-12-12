using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Final
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            FrmHistorial pantalla = new FrmHistorial();
            this.Hide();
            pantalla.ShowDialog();
            this.Show();
            pantalla.Dispose();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            FrmRegistrarIngresos pantalla2 = new FrmRegistrarIngresos();
            this.Hide();
            pantalla2.ShowDialog();
            this.Show();
            pantalla2.Dispose();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmRegistrarGastos pantalla2 = new FrmRegistrarGastos();
            this.Hide();
            pantalla2.ShowDialog();
            this.Show();
            pantalla2.Dispose();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FrmResumen pantalla2 = new FrmResumen();
            this.Hide();
            pantalla2.ShowDialog();
            this.Show();
            pantalla2.Dispose();
        }

    }
}
