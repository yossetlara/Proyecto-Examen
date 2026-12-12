namespace Proyecto_Final
{
    partial class FrmPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblPie = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(32, 138);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(281, 122);
            this.button1.TabIndex = 0;
            this.button1.Text = "Registrar Ingresos";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button1.UseVisualStyleBackColor = false;
            this.button1.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.button1.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.button1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(533, 138);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(281, 122);
            this.button2.TabIndex = 1;
            this.button2.Text = "Registrar Gastos";
            this.button2.Click += new System.EventHandler(this.button2_Click);
            this.button2.UseVisualStyleBackColor = false;
            this.button2.BackColor = System.Drawing.Color.FromArgb(176, 65, 65);
            this.button2.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.button2.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(32, 328);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(281, 122);
            this.button3.TabIndex = 2;
            this.button3.Text = "Historial de movimientos";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.BackColor = System.Drawing.Color.FromArgb(75, 93, 112);
            this.button3.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.button3.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(533, 328);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(281, 122);
            this.button4.TabIndex = 3;
            this.button4.Text = "Resumen";
            this.button4.Click += new System.EventHandler(this.button4_Click);
            this.button4.UseVisualStyleBackColor = false;
            this.button4.BackColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.button4.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.button4.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(993, 559);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmMenu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Size = new System.Drawing.Size(993, 76);
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTitulo.Text = "SMART FINANCE";
            this.lblTitulo.BackColor = System.Drawing.Color.FromArgb(24, 43, 65);
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Location = new System.Drawing.Point(32, 88);
            this.lblSubtitulo.Size = new System.Drawing.Size(929, 32);
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(75, 93, 112);
            this.lblSubtitulo.Text = "Menú principal  /  Selecciona una opción";
            this.lblPie.Name = "lblPie";
            this.lblPie.Location = new System.Drawing.Point(32, 493);
            this.lblPie.Size = new System.Drawing.Size(929, 35);
            this.lblPie.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblPie.ForeColor = System.Drawing.Color.FromArgb(75, 93, 112);
            this.lblPie.Text = "SMART FINANCE  |  Control de finanzas personales";
            this.lblPie.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblPie);
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblPie;

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
    }
}

