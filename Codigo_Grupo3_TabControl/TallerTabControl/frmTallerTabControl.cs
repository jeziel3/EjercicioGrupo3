/*
 * Proyecto: TallerTabControl (Ejercicio Práctico - Grupo 3)
 * Integrantes: Aldas Jostin, Olmos Paul, Castillo Galo
 * Materia: Diseño y Programación de Software (ITID 543)
 */
using System;
using System.Windows.Forms;

namespace TallerTabControl
{
    public partial class frmTallerTabControl : Form
    {
        public frmTallerTabControl()
        {
            InitializeComponent();
        }

        // Cambia a la pestaña de bienvenida (la validación se ejecuta en Selecting)
        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            tabRegistro.SelectedIndex = 1;
        }

        // Regresa a la pestaña de registro
        private void btnVolver_Click(object sender, EventArgs e)
        {
            tabRegistro.SelectedIndex = 0;
        }

        // Valida el nombre antes de cambiar a la pestaña 2 y actualiza el saludo
        private void tabRegistro_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPageIndex == 1 && string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese su nombre antes de continuar.");
                e.Cancel = true;
                txtNombre.Focus();
                return;
            }

            if (e.TabPageIndex == 1)
            {
                lblBienvenida.Text = "¡Bienvenido/a, " + txtNombre.Text.Trim() + "!";
            }
        }
    }
}
