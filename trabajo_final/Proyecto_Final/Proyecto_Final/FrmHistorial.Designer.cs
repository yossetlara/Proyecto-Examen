namespace Proyecto_Final
{
    partial class FrmHistorial
    {
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.DataGridView dgvHistorial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescripcion;

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblFiltro = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.dgvHistorial = new System.Windows.Forms.DataGridView();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).BeginInit();
            this.SuspendLayout();
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Size = new System.Drawing.Size(993, 76);
            this.lblTitulo.Text = "HISTORIAL DE MOVIMIENTOS";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.BackColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblFiltro.Location = new System.Drawing.Point(32, 100);
            this.lblFiltro.Size = new System.Drawing.Size(150, 30);
            this.lblFiltro.Text = "Tipo de movimiento:";
            this.cmbTipo.Location = new System.Drawing.Point(190, 100);
            this.cmbTipo.Size = new System.Drawing.Size(220, 30);
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.Items.AddRange(new object[] { "Todos", "Ingreso", "Gasto" });
            this.btnConsultar.Location = new System.Drawing.Point(430, 94);
            this.btnConsultar.Size = new System.Drawing.Size(150, 40);
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnConsultar.ForeColor = System.Drawing.Color.White;
            this.btnConsultar.UseVisualStyleBackColor = false;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            this.dgvHistorial.Location = new System.Drawing.Point(32, 155);
            this.dgvHistorial.Size = new System.Drawing.Size(929, 320);
            this.dgvHistorial.ReadOnly = true;
            this.dgvHistorial.AllowUserToAddRows = false;
            this.dgvHistorial.AllowUserToDeleteRows = false;
            this.dgvHistorial.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistorial.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistorial.RowHeadersVisible = false;
            this.colFecha.HeaderText = "Fecha";
            this.colTipo.HeaderText = "Tipo";
            this.colCategoria.HeaderText = "Categoría";
            this.colMonto.HeaderText = "Monto (L)";
            this.colDescripcion.HeaderText = "Descripción";
            this.colDescripcion.FillWeight = 180;
            this.dgvHistorial.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colFecha, this.colTipo, this.colCategoria, this.colMonto, this.colDescripcion });
            this.lblCantidad.Location = new System.Drawing.Point(32, 505);
            this.lblCantidad.Size = new System.Drawing.Size(300, 30);
            this.lblCantidad.Text = "Movimientos: 0";
            this.btnVolver.Location = new System.Drawing.Point(811, 495);
            this.btnVolver.Size = new System.Drawing.Size(150, 40);
            this.btnVolver.Text = "Volver";
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(993, 559);
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblFiltro);
            this.Controls.Add(this.cmbTipo);
            this.Controls.Add(this.btnConsultar);
            this.Controls.Add(this.dgvHistorial);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.btnVolver);
            this.Name = "FrmHistorial";
            this.Text = "Historial de movimientos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
