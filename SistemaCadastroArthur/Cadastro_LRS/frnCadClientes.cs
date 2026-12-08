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
    public partial class frnCadClientes : Form
    {
        public frnCadClientes()
        {
            InitializeComponent();
        }

        private void cadUsuario_Click(object sender, EventArgs e)
        {
            string nome = txtNomeCliente.Text;
            string idade = txtIdade.Text;
            string doenca = txtDoenca.Text;
            string cpf = txtCpf.Text;
            string genero = " ";

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(idade) || string.IsNullOrEmpty(doenca) || string.IsNullOrEmpty(cpf))
            {
                MessageBox.Show("Algum campo obrigatório não preenchido", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtNomeCliente.Clear();
                txtNomeCliente.Focus();

                txtIdade.Clear();
                txtDoenca.Clear();
                txtCpf.Clear();
                return;
            }


            if (radioMasc.Checked)
            {
                genero = "Masculino";
            }
            else if (radioFem.Checked)
            {
                genero = "Feminino";
            }
            else
            {
                genero = "Cliente preferiu não declarar";
            }

            frnConfirmarCliente frnConfirm = new frnConfirmarCliente(nome, idade, doenca, cpf, genero);
            frnConfirm.ShowDialog();
            this.Hide();
        }

        private void txtCpf_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblIdade_Click(object sender, EventArgs e)
        {

        }

        private void lblDoença_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
