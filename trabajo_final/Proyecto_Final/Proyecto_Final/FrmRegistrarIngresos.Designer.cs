namespace Proyecto_Final
{
    partial class FrmRegistrarIngresos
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblMonto = new System.Windows.Forms.Label();
            this.txtMonto = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.lblRegistro = new System.Windows.Forms.Label();
            this.dgvMovimientos = new System.Windows.Forms.DataGridView();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SuspendLayout();
            // 
            // FrmRegistrarIngresos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(993, 650);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmRegistrarIngresos";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmRegistrarIngresos";
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Size = new System.Drawing.Size(993, 76);
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTitulo.Text = "REGISTRAR INGRESOS";
            this.lblTitulo.BackColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Location = new System.Drawing.Point(32, 88);
            this.lblSubtitulo.Size = new System.Drawing.Size(929, 32);
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(75, 93, 112);
            this.lblSubtitulo.Text = "Registra y organiza tus entradas de dinero.";
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Location = new System.Drawing.Point(32, 140);
            this.lblFecha.Size = new System.Drawing.Size(200, 27);
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblFecha.Text = "Fecha";
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Location = new System.Drawing.Point(32, 171);
            this.dtpFecha.Size = new System.Drawing.Size(280, 32);
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.dtpFecha.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Location = new System.Drawing.Point(350, 140);
            this.lblCategoria.Size = new System.Drawing.Size(240, 27);
            this.lblCategoria.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategoria.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblCategoria.Text = "Categoría";
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Location = new System.Drawing.Point(350, 171);
            this.cmbCategoria.Size = new System.Drawing.Size(280, 32);
            this.cmbCategoria.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.cmbCategoria.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Location = new System.Drawing.Point(668, 140);
            this.lblMonto.Size = new System.Drawing.Size(250, 27);
            this.lblMonto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMonto.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblMonto.Text = "Monto (L)";
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Location = new System.Drawing.Point(668, 171);
            this.txtMonto.Size = new System.Drawing.Size(293, 32);
            this.txtMonto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.txtMonto.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.txtMonto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Location = new System.Drawing.Point(32, 221);
            this.lblDescripcion.Size = new System.Drawing.Size(300, 27);
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblDescripcion.Text = "Descripción";
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Location = new System.Drawing.Point(32, 252);
            this.txtDescripcion.Size = new System.Drawing.Size(929, 32);
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.txtDescripcion.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.txtDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Location = new System.Drawing.Point(32, 310);
            this.btnGuardar.Size = new System.Drawing.Size(210, 48);
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Location = new System.Drawing.Point(260, 310);
            this.btnLimpiar.Size = new System.Drawing.Size(210, 48);
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(75, 93, 112);
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Location = new System.Drawing.Point(751, 310);
            this.btnVolver.Size = new System.Drawing.Size(210, 48);
            this.btnVolver.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnVolver.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnVolver.Text = "Volver";
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            this.btnVolver.BackColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.UseVisualStyleBackColor = false;
            this.lblRegistro.Name = "lblRegistro";
            this.lblRegistro.Location = new System.Drawing.Point(32, 382);
            this.lblRegistro.Size = new System.Drawing.Size(500, 27);
            this.lblRegistro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRegistro.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblRegistro.Text = "Movimientos registrados";
            this.dgvMovimientos.Name = "dgvMovimientos";
            this.dgvMovimientos.Location = new System.Drawing.Point(32, 416);
            this.dgvMovimientos.Size = new System.Drawing.Size(929, 205);
            this.dgvMovimientos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.dgvMovimientos.ForeColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.dgvMovimientos.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvMovimientos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvMovimientos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovimientos.RowHeadersVisible = false;
            this.colFecha.Name = "colFecha";
            this.colFecha.HeaderText = "Fecha";
            this.colCategoria.Name = "colCategoria";
            this.colCategoria.HeaderText = "Categoría";
            this.colMonto.Name = "colMonto";
            this.colMonto.HeaderText = "Monto (L)";
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.HeaderText = "Descripción";
            this.dgvMovimientos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colFecha, this.colCategoria, this.colMonto, this.colDescripcion });
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.cmbCategoria);
            this.Controls.Add(this.lblMonto);
            this.Controls.Add(this.txtMonto);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.lblRegistro);
            this.Controls.Add(this.dgvMovimientos);
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.TextBox txtMonto;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Label lblRegistro;
        private System.Windows.Forms.DataGridView dgvMovimientos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescripcion;
    }
}