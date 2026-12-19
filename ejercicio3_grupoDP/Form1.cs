using System.Diagnostics.Eventing.Reader;

namespace ejercicio3_grupoDP
{
    public partial class frmTabControl : Form
    {
        //Variables globales para poder usar la pestana de la beca 
        //Y un textbox para escribir el motivo 
        private TabPage tpBeca;
        private TextBox txtMotivoBeca;
        public frmTabControl()
        {
            InitializeComponent();
        }

        private void txtCorreo_TextChanged(object sender, EventArgs e)
        {

        }
        //Evento para mover a la pestaña en la posición 2
        private void btnSigue_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 2;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        //Evento para anadir informacion cuando se cargue el load 
        private void frmTabControl_Load(object sender, EventArgs e)
        {

            cmbMateria.Items.Add("Programacion visual");
            cmbMateria.Items.Add("Base de datos");
            cmbMateria.Items.Add("Ingeneria de Software");
            cmbMateria.Items.Add("Redes de computadores");

        }

        //Evennto para mover a la siguiente pestanma 
        private void btnSigue1_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 1;
        }

        //evento para regresar a la ventana anterior
        private void btnAnterior2_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 0;
        }
        //Evento  para retrocede dinámicamente una pestaña respecto a la actual
        private void btnAnterior3_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = tabAsistente.SelectedIndex - 1;
        }

        // Permite validar datos y cancelar el cambio si falta información.
        private void tabAsistente_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPageIndex > 0 &&
                (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCorreo.Text)))
            {
                MessageBox.Show("Complete su nombre y correo antes de avanzar.");
                e.Cancel = true;
                return;
            }

            if (e.TabPageIndex > tabAsistente.TabPages.IndexOf(tpAsistente) && cmbMateria.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una materia antes de continuar.");
                e.Cancel = true;
            }
        }
        // Evento: se ejecuta cuando el usuario marca o desmarca la casilla de beca.
        private void chkBeca_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBeca.Checked)
            {
                tpBeca = new TabPage();
                tpBeca.Name = "tpBeca";
                tpBeca.Text = "Beca";
                tpBeca.UseVisualStyleBackColor = true;

                Label lblMotivoBeca = new Label();
                lblMotivoBeca.AutoSize = true;
                lblMotivoBeca.Location = new Point(24, 24);
                lblMotivoBeca.Text = "Motivo de solicitud";

                txtMotivoBeca = new TextBox();
                txtMotivoBeca.Name = "txtMotivoBeca";
                txtMotivoBeca.Multiline = true;
                txtMotivoBeca.Location = new Point(24, 50);
                txtMotivoBeca.Size = new Size(430, 150);

                tpBeca.Controls.Add(lblMotivoBeca);
                tpBeca.Controls.Add(txtMotivoBeca);


                tabAsistente.TabPages.Insert(2, tpBeca);
            }
            else
            {
                tabAsistente.TabPages.Remove(tpBeca);

            }
        }
        // Evento: se ejecuta DESPUÉS de que el usuario cambia de pestaña.
        private void tabAsistente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabAsistente.SelectedTab == tpResumen)
            {
                string nombre = txtNombre.Text.Trim();
                string correo = txtCorreo.Text.Trim();
                string materia;
                if (cmbMateria.SelectedIndex == null)
                {
                    materia = cmbMateria.SelectedIndex.ToString();
                }
                else
                {
                    materia = "No seleccionada";
                }
                string beca;
                if (chkBeca.Checked)
                {
                    beca = "Si";
                }
                else
                {
                    beca = "No";
                }
                string resumen = "Resumen de datos:\r\n\r\n" +
                   "Nombre completo: " + nombre + "\r\n" +
                   "Correo electrónico: " + correo + "\r\n" +
                   "Materia elegida: " + materia + "\r\n" +
                   "Solicitó beca: " + beca;
                if (chkBeca.Checked && txtMotivoBeca != null &&
                    !string.IsNullOrWhiteSpace(txtMotivoBeca.Text.Trim()))
                {
                    resumen = resumen + "\r\nMotivo de beca: " + txtMotivoBeca.Text.Trim();
                }
                lblResumen.Text = resumen;
            }
            }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Registro completado correctamente");
        }
    }
}
