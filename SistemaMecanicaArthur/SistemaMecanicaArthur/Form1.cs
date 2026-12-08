namespace SistemaMecanicaArthur
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "arthur" && txtSenha.Text == "1234") 
            {
                Painel menu = new Painel();
                menu.ShowDialog();

                this.Hide();


            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos!");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
