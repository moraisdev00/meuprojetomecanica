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
    public partial class frnConfirmarEquipamento : Form
    {
        public frnConfirmarEquipamento(string nomeEquip, string Quant, string Preco, string Fornecedor)
        {
            InitializeComponent();
            lblResultNome.Text = nomeEquip;
            lblResultQuant.Text = Quant;
            lblResultPreco.Text = Preco;
            lblResultFornecedor.Text = Fornecedor;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Cadastro de Equipamento Concluido com Sucesso", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Hide();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            frnCadEquipamentos cadEquipamentos = new frnCadEquipamentos();
            cadEquipamentos.Show();
            this.Hide();
        }
    }
}
