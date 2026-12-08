namespace Cadastro_LRS
{
    public partial class frnLogin : Form
    {
        public frnLogin()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtIdade.Text))
            {
                // Alerta Usuario
                MessageBox.Show("Algum campo obrigatório não preenchido", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
                txtNome.Clear();
                txtNome.Focus();

                txtIdade.Clear();

                return;
            }
            this.Hide();

            frnMenu menu = new frnMenu(txtNome.Text);
            menu.Show();
        }
    }
}
