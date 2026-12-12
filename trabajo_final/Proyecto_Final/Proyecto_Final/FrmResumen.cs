using System;
using System.Windows.Forms;

namespace Proyecto_Final
{
    public partial class FrmResumen : Form
    {
        public FrmResumen()
        {
            InitializeComponent();
            dtpDesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpHasta.Value = DateTime.Today;
            dgvResumen.ReadOnly = true;
            dgvResumen.AllowUserToAddRows = false;
            btnConsultar.Click += btnConsultar_Click;
            Consultar();
        }

        private void Consultar()
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("Revise el rango de fechas.");
                return;
            }
            double ingresos = 0;
            double gastos = 0;
            dgvResumen.Rows.Clear();
            foreach (Movimiento movimiento in Registro.ObtenerMovimientos())
            {
                if (movimiento.Fecha >= dtpDesde.Value.Date && movimiento.Fecha <= dtpHasta.Value.Date)
                {
                    if (movimiento.Tipo == "Ingreso")
                        ingresos = ingresos + movimiento.Monto;
                    else
                        gastos = gastos + movimiento.Monto;
                    dgvResumen.Rows.Add(movimiento.Fecha.ToShortDateString(), movimiento.Tipo, movimiento.Categoria, movimiento.Monto.ToString("F2"));
                }
            }
            lblValorIngresos.Text = "L " + ingresos.ToString("F2");
            lblValorGastos.Text = "L " + gastos.ToString("F2");
            lblValorSaldo.Text = "L " + (ingresos - gastos).ToString("F2");
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            Consultar();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
