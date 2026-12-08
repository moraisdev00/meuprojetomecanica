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
    public partial class frnMenu : Form
    {
        public frnMenu(string nomeUsuario)
        {
            InitializeComponent();
            lblOla.Text = "Bem Vindo(a), " + nomeUsuario + "!";
            int PanelSize = panelNome.Width;
            int TxtSize = lblOla.Width;

            lblOla.Left = (PanelSize - TxtSize) / 2;

        }

        public frnMenu()
        {
            InitializeComponent();

        }

        private void frnMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void trocaDeUsuárioToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frnLogin Login = new frnLogin();
            Login.Show();
            this.Hide();
        }

        private void sairDoSistemaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frnSobre sobre = new frnSobre();
            sobre.ShowDialog();
        }

        private void equipamentosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frnCadEquipamentos cadEquip = new frnCadEquipamentos();
            cadEquip.Show();
            
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frnCadClientes frnCadClientes = new frnCadClientes();
            frnCadClientes.Show();
        }
    }
}
