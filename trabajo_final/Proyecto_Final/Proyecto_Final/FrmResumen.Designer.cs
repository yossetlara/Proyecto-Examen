namespace Proyecto_Final
{
    partial class FrmResumen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblIngresos = new System.Windows.Forms.Label();
            this.lblValorIngresos = new System.Windows.Forms.Label();
            this.lblGastos = new System.Windows.Forms.Label();
            this.lblValorGastos = new System.Windows.Forms.Label();
            this.lblSaldo = new System.Windows.Forms.Label();
            this.lblValorSaldo = new System.Windows.Forms.Label();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.lblMovimientos = new System.Windows.Forms.Label();
            this.dgvResumen = new System.Windows.Forms.DataGridView();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SuspendLayout();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(993, 650);
            this.Text = "FrmResumen";
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Size = new System.Drawing.Size(993, 76);
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTitulo.Text = "RESUMEN FINANCIERO";
            this.lblTitulo.BackColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Location = new System.Drawing.Point(32, 88);
            this.lblSubtitulo.Size = new System.Drawing.Size(929, 32);
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(75, 93, 112);
            this.lblSubtitulo.Text = "Consulta el balance de tus movimientos.";
            this.lblIngresos.Name = "lblIngresos";
            this.lblIngresos.Location = new System.Drawing.Point(32, 140);
            this.lblIngresos.Size = new System.Drawing.Size(293, 38);
            this.lblIngresos.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblIngresos.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblIngresos.Text = "Total de ingresos";
            this.lblIngresos.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblIngresos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblValorIngresos.Name = "lblValorIngresos";
            this.lblValorIngresos.Location = new System.Drawing.Point(32, 178);
            this.lblValorIngresos.Size = new System.Drawing.Size(293, 72);
            this.lblValorIngresos.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblValorIngresos.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblValorIngresos.Text = "L 0.00";
            this.lblValorIngresos.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblValorIngresos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGastos.Name = "lblGastos";
            this.lblGastos.Location = new System.Drawing.Point(350, 140);
            this.lblGastos.Size = new System.Drawing.Size(293, 38);
            this.lblGastos.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblGastos.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblGastos.Text = "Total de gastos";
            this.lblGastos.BackColor = System.Drawing.Color.FromArgb(176, 65, 65);
            this.lblGastos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblValorGastos.Name = "lblValorGastos";
            this.lblValorGastos.Location = new System.Drawing.Point(350, 178);
            this.lblValorGastos.Size = new System.Drawing.Size(293, 72);
            this.lblValorGastos.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblValorGastos.ForeColor = System.Drawing.Color.FromArgb(176, 65, 65);
            this.lblValorGastos.Text = "L 0.00";
            this.lblValorGastos.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblValorGastos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Location = new System.Drawing.Point(668, 140);
            this.lblSaldo.Size = new System.Drawing.Size(293, 38);
            this.lblSaldo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSaldo.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblSaldo.Text = "Saldo disponible";
            this.lblSaldo.BackColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblValorSaldo.Name = "lblValorSaldo";
            this.lblValorSaldo.Location = new System.Drawing.Point(668, 178);
            this.lblValorSaldo.Size = new System.Drawing.Size(293, 72);
            this.lblValorSaldo.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblValorSaldo.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblValorSaldo.Text = "L 0.00";
            this.lblValorSaldo.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblValorSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Location = new System.Drawing.Point(32, 280);
            this.lblDesde.Size = new System.Drawing.Size(200, 27);
            this.lblDesde.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDesde.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblDesde.Text = "Desde";
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Location = new System.Drawing.Point(32, 310);
            this.dtpDesde.Size = new System.Drawing.Size(240, 32);
            this.dtpDesde.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.dtpDesde.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Location = new System.Drawing.Point(292, 280);
            this.lblHasta.Size = new System.Drawing.Size(200, 27);
            this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHasta.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblHasta.Text = "Hasta";
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Location = new System.Drawing.Point(292, 310);
            this.dtpHasta.Size = new System.Drawing.Size(240, 32);
            this.dtpHasta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.dtpHasta.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Location = new System.Drawing.Point(550, 300);
            this.btnConsultar.Size = new System.Drawing.Size(200, 48);
            this.btnConsultar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnConsultar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnConsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultar.UseVisualStyleBackColor = false;
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Location = new System.Drawing.Point(769, 300);
            this.btnVolver.Size = new System.Drawing.Size(192, 48);
            this.btnVolver.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnVolver.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnVolver.Text = "Volver";
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            this.btnVolver.BackColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.UseVisualStyleBackColor = false;
            this.lblMovimientos.Name = "lblMovimientos";
            this.lblMovimientos.Location = new System.Drawing.Point(32, 374);
            this.lblMovimientos.Size = new System.Drawing.Size(400, 27);
            this.lblMovimientos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMovimientos.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblMovimientos.Text = "Resumen de movimientos";
            this.dgvResumen.Name = "dgvResumen";
            this.dgvResumen.Location = new System.Drawing.Point(32, 410);
            this.dgvResumen.Size = new System.Drawing.Size(929, 210);
            this.dgvResumen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.dgvResumen.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.dgvResumen.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvResumen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResumen.RowHeadersVisible = false;
            this.colFecha.Name = "colFecha";
            this.colFecha.HeaderText = "Fecha";
            this.colTipo.Name = "colTipo";
            this.colTipo.HeaderText = "Tipo";
            this.colCategoria.Name = "colCategoria";
            this.colCategoria.HeaderText = "Categoría";
            this.colMonto.Name = "colMonto";
            this.colMonto.HeaderText = "Monto (L)";
            this.dgvResumen.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colFecha, this.colTipo, this.colCategoria, this.colMonto });
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblIngresos);
            this.Controls.Add(this.lblValorIngresos);
            this.Controls.Add(this.lblGastos);
            this.Controls.Add(this.lblValorGastos);
            this.Controls.Add(this.lblSaldo);
            this.Controls.Add(this.lblValorSaldo);
            this.Controls.Add(this.lblDesde);
            this.Controls.Add(this.dtpDesde);
            this.Controls.Add(this.lblHasta);
            this.Controls.Add(this.dtpHasta);
            this.Controls.Add(this.btnConsultar);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.lblMovimientos);
            this.Controls.Add(this.dgvResumen);
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblIngresos;
        private System.Windows.Forms.Label lblValorIngresos;
        private System.Windows.Forms.Label lblGastos;
        private System.Windows.Forms.Label lblValorGastos;
        private System.Windows.Forms.Label lblSaldo;
        private System.Windows.Forms.Label lblValorSaldo;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Label lblMovimientos;
        private System.Windows.Forms.DataGridView dgvResumen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonto;
    }
}