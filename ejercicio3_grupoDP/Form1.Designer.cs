namespace ejercicio3_grupoDP
{
    partial class frmTabControl
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabAsistente = new TabControl();
            tpDatos = new TabPage();
            btnSigue1 = new Button();
            lblCorreo = new Label();
            lblNombre = new Label();
            txtCorreo = new TextBox();
            txtNombre = new TextBox();
            chkBeca = new CheckBox();
            tpAsistente = new TabPage();
            lblMateria = new Label();
            btnSigue2 = new Button();
            btnAnterior2 = new Button();
            cmbMateria = new ComboBox();
            tpResumen = new TabPage();
            btnConfirmar = new Button();
            btnAnterior3 = new Button();
            label1 = new Label();
            tabAsistente.SuspendLayout();
            tpDatos.SuspendLayout();
            tpAsistente.SuspendLayout();
            tpResumen.SuspendLayout();
            SuspendLayout();
            // 
            // tabAsistente
            // 
            tabAsistente.Controls.Add(tpDatos);
            tabAsistente.Controls.Add(tpAsistente);
            tabAsistente.Controls.Add(tpResumen);
            tabAsistente.Location = new Point(12, 12);
            tabAsistente.Name = "tabAsistente";
            tabAsistente.SelectedIndex = 0;
            tabAsistente.Size = new Size(916, 401);
            tabAsistente.TabIndex = 0;
            tabAsistente.SelectedIndexChanged += tabAsistente_SelectedIndexChanged;
            tabAsistente.Selecting += tabAsistente_Selecting;
            // 
            // tpDatos
            // 
            tpDatos.Controls.Add(btnSigue1);
            tpDatos.Controls.Add(lblCorreo);
            tpDatos.Controls.Add(lblNombre);
            tpDatos.Controls.Add(txtCorreo);
            tpDatos.Controls.Add(txtNombre);
            tpDatos.Controls.Add(chkBeca);
            tpDatos.Location = new Point(4, 24);
            tpDatos.Name = "tpDatos";
            tpDatos.Padding = new Padding(3);
            tpDatos.Size = new Size(908, 373);
            tpDatos.TabIndex = 0;
            tpDatos.Text = "1. Datos Personales";
            tpDatos.UseVisualStyleBackColor = true;
            // 
            // btnSigue1
            // 
            btnSigue1.Location = new Point(418, 217);
            btnSigue1.Name = "btnSigue1";
            btnSigue1.Size = new Size(75, 30);
            btnSigue1.TabIndex = 6;
            btnSigue1.Text = "Siguiente";
            btnSigue1.UseVisualStyleBackColor = true;
            btnSigue1.Click += btnSigue1_Click;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(33, 142);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(108, 15);
            lblCorreo.TabIndex = 5;
            lblCorreo.Text = "Correo electronico:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(31, 68);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(110, 15);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre Completo:";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(31, 172);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(308, 23);
            txtCorreo.TabIndex = 2;
            txtCorreo.TextChanged += txtCorreo_TextChanged;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(31, 97);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(308, 23);
            txtNombre.TabIndex = 1;
            // 
            // chkBeca
            // 
            chkBeca.AutoSize = true;
            chkBeca.Location = new Point(31, 217);
            chkBeca.Name = "chkBeca";
            chkBeca.Size = new Size(158, 19);
            chkBeca.TabIndex = 0;
            chkBeca.Text = "Solicitar Beca Academica";
            chkBeca.UseVisualStyleBackColor = true;
            chkBeca.CheckedChanged += chkBeca_CheckedChanged;
            // 
            // tpAsistente
            // 
            tpAsistente.Controls.Add(lblMateria);
            tpAsistente.Controls.Add(btnSigue2);
            tpAsistente.Controls.Add(btnAnterior2);
            tpAsistente.Controls.Add(cmbMateria);
            tpAsistente.Location = new Point(4, 24);
            tpAsistente.Name = "tpAsistente";
            tpAsistente.Padding = new Padding(3);
            tpAsistente.Size = new Size(908, 373);
            tpAsistente.TabIndex = 1;
            tpAsistente.Text = "2. Seleccion de materia";
            tpAsistente.UseVisualStyleBackColor = true;
            // 
            // lblMateria
            // 
            lblMateria.AutoSize = true;
            lblMateria.Location = new Point(81, 31);
            lblMateria.Name = "lblMateria";
            lblMateria.Size = new Size(55, 15);
            lblMateria.TabIndex = 3;
            lblMateria.Text = "Materias:";
            // 
            // btnSigue2
            // 
            btnSigue2.Location = new Point(373, 160);
            btnSigue2.Name = "btnSigue2";
            btnSigue2.Size = new Size(75, 23);
            btnSigue2.TabIndex = 2;
            btnSigue2.Text = "Siguiente";
            btnSigue2.UseVisualStyleBackColor = true;
            btnSigue2.Click += btnSigue_Click;
            // 
            // btnAnterior2
            // 
            btnAnterior2.Location = new Point(81, 160);
            btnAnterior2.Name = "btnAnterior2";
            btnAnterior2.Size = new Size(75, 23);
            btnAnterior2.TabIndex = 1;
            btnAnterior2.Text = "Anterior";
            btnAnterior2.UseVisualStyleBackColor = true;
            btnAnterior2.Click += btnAnterior2_Click;
            // 
            // cmbMateria
            // 
            cmbMateria.FormattingEnabled = true;
            cmbMateria.Location = new Point(81, 49);
            cmbMateria.Name = "cmbMateria";
            cmbMateria.Size = new Size(367, 23);
            cmbMateria.TabIndex = 0;
            // 
            // tpResumen
            // 
            tpResumen.Controls.Add(btnConfirmar);
            tpResumen.Controls.Add(btnAnterior3);
            tpResumen.Controls.Add(label1);
            tpResumen.Location = new Point(4, 24);
            tpResumen.Name = "tpResumen";
            tpResumen.Padding = new Padding(3);
            tpResumen.Size = new Size(908, 373);
            tpResumen.TabIndex = 2;
            tpResumen.Text = "3. Confirmacion";
            tpResumen.UseVisualStyleBackColor = true;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(314, 213);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(75, 23);
            btnConfirmar.TabIndex = 2;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            // 
            // btnAnterior3
            // 
            btnAnterior3.Location = new Point(65, 213);
            btnAnterior3.Name = "btnAnterior3";
            btnAnterior3.Size = new Size(75, 23);
            btnAnterior3.TabIndex = 1;
            btnAnterior3.Text = "Anterior";
            btnAnterior3.UseVisualStyleBackColor = true;
            btnAnterior3.Click += btnAnterior3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(56, 49);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 0;
            label1.Text = "Resumen de datos: ";
            label1.Click += label1_Click;
            // 
            // frmTabControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1042, 450);
            Controls.Add(tabAsistente);
            Name = "frmTabControl";
            Text = "frm";
            Load += frmTabControl_Load;
            tabAsistente.ResumeLayout(false);
            tpDatos.ResumeLayout(false);
            tpDatos.PerformLayout();
            tpAsistente.ResumeLayout(false);
            tpAsistente.PerformLayout();
            tpResumen.ResumeLayout(false);
            tpResumen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabAsistente;
        private TabPage tpDatos;
        private TabPage tpAsistente;
        private Button btn;
        private TextBox txtCorreo;
        private TextBox txtNombre;
        private CheckBox chkBeca;
        private Label lblCorreo;
        private Label lblNombre;
        private Button btnSigue2;
        private Button btnAnterior2;
        private ComboBox cmbMateria;
        private TabPage tpResumen;
        private Label lblMateria;
        private Button btnConfirmar;
        private Button btnAnterior3;
        private Label label1;
        private Button btnSigue1;
    }
}
