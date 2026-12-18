namespace TallerTabControl
{
    partial class frmTallerTabControl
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
            this.tabRegistro = new System.Windows.Forms.TabControl();
            this.tpPaso1 = new System.Windows.Forms.TabPage();
            this.btnSiguiente = new System.Windows.Forms.Button();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.tpPaso2 = new System.Windows.Forms.TabPage();
            this.btnVolver = new System.Windows.Forms.Button();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.tabRegistro.SuspendLayout();
            this.tpPaso1.SuspendLayout();
            this.tpPaso2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabRegistro
            // 
            this.tabRegistro.Controls.Add(this.tpPaso1);
            this.tabRegistro.Controls.Add(this.tpPaso2);
            this.tabRegistro.Location = new System.Drawing.Point(12, 12);
            this.tabRegistro.Name = "tabRegistro";
            this.tabRegistro.SelectedIndex = 0;
            this.tabRegistro.Size = new System.Drawing.Size(400, 215);
            this.tabRegistro.TabIndex = 0;
            this.tabRegistro.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tabRegistro_Selecting);
            // 
            // tpPaso1
            // 
            this.tpPaso1.Controls.Add(this.btnSiguiente);
            this.tpPaso1.Controls.Add(this.txtNombre);
            this.tpPaso1.Controls.Add(this.lblNombre);
            this.tpPaso1.Location = new System.Drawing.Point(4, 22);
            this.tpPaso1.Name = "tpPaso1";
            this.tpPaso1.Padding = new System.Windows.Forms.Padding(3);
            this.tpPaso1.Size = new System.Drawing.Size(392, 189);
            this.tpPaso1.TabIndex = 0;
            this.tpPaso1.Text = "1. Registro";
            this.tpPaso1.UseVisualStyleBackColor = true;
            // 
            // btnSiguiente
            // 
            this.btnSiguiente.Location = new System.Drawing.Point(254, 115);
            this.btnSiguiente.Name = "btnSiguiente";
            this.btnSiguiente.Size = new System.Drawing.Size(100, 32);
            this.btnSiguiente.TabIndex = 2;
            this.btnSiguiente.Text = "Siguiente";
            this.btnSiguiente.UseVisualStyleBackColor = true;
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(24, 55);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(330, 23);
            this.txtNombre.TabIndex = 1;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(24, 30);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(102, 13);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Ingrese su nombre:";
            // 
            // tpPaso2
            // 
            this.tpPaso2.Controls.Add(this.btnVolver);
            this.tpPaso2.Controls.Add(this.lblBienvenida);
            this.tpPaso2.Location = new System.Drawing.Point(4, 22);
            this.tpPaso2.Name = "tpPaso2";
            this.tpPaso2.Padding = new System.Windows.Forms.Padding(3);
            this.tpPaso2.Size = new System.Drawing.Size(392, 189);
            this.tpPaso2.TabIndex = 1;
            this.tpPaso2.Text = "2. Bienvenida";
            this.tpPaso2.UseVisualStyleBackColor = true;
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(24, 115);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(100, 32);
            this.btnVolver.TabIndex = 1;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.Location = new System.Drawing.Point(24, 45);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(191, 20);
            this.lblBienvenida.TabIndex = 0;
            this.lblBienvenida.Text = "Aquí aparecerá su saludo";
            // 
            // frmTallerTabControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 241);
            this.Controls.Add(this.tabRegistro);
            this.Name = "frmTallerTabControl";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Taller Práctico - TabControl";
            this.tabRegistro.ResumeLayout(false);
            this.tpPaso1.ResumeLayout(false);
            this.tpPaso1.PerformLayout();
            this.tpPaso2.ResumeLayout(false);
            this.tpPaso2.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabRegistro;
        private System.Windows.Forms.TabPage tpPaso1;
        private System.Windows.Forms.Button btnSiguiente;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TabPage tpPaso2;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Label lblBienvenida;
    }
}

