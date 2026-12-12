using System;
using System.Windows.Forms;

namespace Proyecto_Final
{
    public partial class FrmHistorial : Form
    {
        public FrmHistorial()
        {
            InitializeComponent();
            cmbTipo.SelectedIndex = 0;
            CargarMovimientos();
        }

        // Consulta los movimientos guardados en la clase Registro.
        private void CargarMovimientos()
        {
            dgvHistorial.Rows.Clear();
            foreach (Movimiento movimiento in Registro.ObtenerMovimientos())
            {
                if (cmbTipo.Text == "Todos" || cmbTipo.Text == movimiento.Tipo)
                {
                    dgvHistorial.Rows.Add(movimiento.Fecha.ToShortDateString(),
                        movimiento.Tipo, movimiento.Categoria,
                        movimiento.Monto.ToString("F2"), movimiento.Descripcion);
                }
            }
            lblCantidad.Text = "Movimientos: " + dgvHistorial.Rows.Count;
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            CargarMovimientos();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
