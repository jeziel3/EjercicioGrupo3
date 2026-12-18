namespace ejercicio3_grupoDP
{
    public partial class frmTabControl : Form
    {
        private TabPage tpBeca;
        private TextBox txtMotivoBeca;
        public frmTabControl()
        {
            InitializeComponent();
        }

        private void txtCorreo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSigue_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 2;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmTabControl_Load(object sender, EventArgs e)
        {

            cmbMateria.Items.Add("Programacion visual");
            cmbMateria.Items.Add("Base de datos");
            cmbMateria.Items.Add("Ingeneria de Software");
            cmbMateria.Items.Add("Redes de computadores");

        }

        private void btnSigue1_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 1;
        }

        private void btnAnterior2_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 0;
        }

        private void btnAnterior3_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = tabAsistente.SelectedIndex - 1;
        }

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

        private void tabAsistente_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }
    }
}
