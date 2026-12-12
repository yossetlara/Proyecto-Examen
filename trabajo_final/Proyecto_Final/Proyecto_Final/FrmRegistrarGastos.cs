using System;
using System.Windows.Forms;

namespace Proyecto_Final
{
    public partial class FrmRegistrarGastos : Form
    {
        public FrmRegistrarGastos()
        {
            InitializeComponent();
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("Alimentacion");
            cmbCategoria.Items.Add("Transporte");
            cmbCategoria.Items.Add("Servicios");
            cmbCategoria.Items.Add("Educacion");
            cmbCategoria.Items.Add("Otros");
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            dgvMovimientos.ReadOnly = true;
            dgvMovimientos.AllowUserToAddRows = false;
            btnGuardar.Click += btnGuardar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            MostrarMovimientos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            double monto;
            if (cmbCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una categoria.");
                return;
            }
            if (!double.TryParse(txtMonto.Text, out monto) || monto <= 0 || double.IsNaN(monto) || double.IsInfinity(monto))
            {
                MessageBox.Show("Ingrese un monto valido.");
                return;
            }
            Movimiento movimiento = new Movimiento();
            movimiento.Fecha = dtpFecha.Value.Date;
            movimiento.Categoria = cmbCategoria.Text;
            movimiento.Monto = monto;
            movimiento.Descripcion = txtDescripcion.Text;
            movimiento.Tipo = "Gasto";
            Registro.Agregar(movimiento);
            MostrarMovimientos();
            Limpiar();
            MessageBox.Show("Registro guardado correctamente.");
        }

        private void MostrarMovimientos()
        {
            dgvMovimientos.Rows.Clear();
            foreach (Movimiento movimiento in Registro.ObtenerMovimientos())
            {
                if (movimiento.Tipo == "Gasto")
                {
                    dgvMovimientos.Rows.Add(movimiento.Fecha.ToShortDateString(), movimiento.Categoria, movimiento.Monto.ToString("F2"), movimiento.Descripcion);
                }
            }
        }

        private void Limpiar()
        {
            dtpFecha.Value = DateTime.Today;
            cmbCategoria.SelectedIndex = -1;
            txtMonto.Clear();
            txtDescripcion.Clear();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void FrmRegistrarGastos_Load(object sender, EventArgs e)
        {

        }
    }
}
