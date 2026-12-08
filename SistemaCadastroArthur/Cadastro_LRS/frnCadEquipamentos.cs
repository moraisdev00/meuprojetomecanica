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
    public partial class frnCadEquipamentos : Form
    {
        public frnCadEquipamentos()
        {
            InitializeComponent();
        }

        private void lblQuant_Click(object sender, EventArgs e)
        {

        }

        private void btnCadEquip_Click(object sender, EventArgs e)
        {
            string NomeEquip = txtNome.Text;
            string Quant = txtQuant.Text;
            string Preco = txtPreco.Text;
            string Fornecedor = txtFornecedor.Text;

            if (string.IsNullOrEmpty(NomeEquip) || string.IsNullOrEmpty(Quant) || string.IsNullOrEmpty(Preco) || string.IsNullOrEmpty(Fornecedor))
            {
                MessageBox.Show("Algum campo obrigatório não preenchido", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtNome.Clear();
                txtNome.Focus();

                txtQuant.Clear();
                txtPreco.Clear();
                txtFornecedor.Clear();
                return;
            }

            frnConfirmarEquipamento frnConfirm = new frnConfirmarEquipamento(NomeEquip, Quant, Preco, Fornecedor);
            frnConfirm.ShowDialog();
            this.Hide();
        }
    }
}
