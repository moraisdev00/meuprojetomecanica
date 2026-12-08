using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cadastro_LRS
{
    public partial class frnConfirmarCliente : Form
    {
        public frnConfirmarCliente(string nome, string idade, string doenca, string cpf, string genero)
        {
            InitializeComponent();
            lblResultNome.Text = nome;
            lblResultIdade.Text = idade;
            lblResultDoenca.Text = doenca;
            lblResultCpf.Text = cpf;
            lblResultGenero.Text = genero;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Cadastro de Cliente Concluido com Sucesso", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Hide();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            frnCadClientes cadClientes = new frnCadClientes();
            cadClientes.Show();
            this.Hide();
        }

        private void lblIdade_Click(object sender, EventArgs e)
        {

        }

        private void lblDoenca_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
