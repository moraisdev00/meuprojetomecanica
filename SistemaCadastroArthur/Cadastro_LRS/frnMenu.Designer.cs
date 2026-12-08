namespace Cadastro_LRS
{
    partial class frnMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnClientes = new Button();
            lblPainel = new Label();
            btnEstoque = new Button();
            btnSuporte = new Button();
            btnSair = new Button();
            panel1 = new Panel();
            panelNome = new Panel();
            lblOla = new Label();
            menuStrip1 = new MenuStrip();
            sistemaToolStripMenuItem = new ToolStripMenuItem();
            trocaDeUsuárioToolStripMenuItem = new ToolStripMenuItem();
            sairDoSistemaToolStripMenuItem = new ToolStripMenuItem();
            cadastroToolStripMenuItem = new ToolStripMenuItem();
            equipamentosToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            ajudaToolStripMenuItem = new ToolStripMenuItem();
            sobreToolStripMenuItem = new ToolStripMenuItem();
            panel1.SuspendLayout();
            panelNome.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(81, 259);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(457, 71);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "CLIENTES";
            btnClientes.UseVisualStyleBackColor = true;
            // 
            // lblPainel
            // 
            lblPainel.AutoSize = true;
            lblPainel.Font = new Font("Segoe UI", 12F);
            lblPainel.ForeColor = SystemColors.ActiveCaptionText;
            lblPainel.Location = new Point(31, 23);
            lblPainel.Name = "lblPainel";
            lblPainel.Size = new Size(136, 21);
            lblPainel.TabIndex = 1;
            lblPainel.Text = "Painel de Controle";
            // 
            // btnEstoque
            // 
            btnEstoque.Location = new Point(81, 336);
            btnEstoque.Name = "btnEstoque";
            btnEstoque.Size = new Size(457, 71);
            btnEstoque.TabIndex = 2;
            btnEstoque.Text = "ESTOQUE";
            btnEstoque.UseVisualStyleBackColor = true;
            // 
            // btnSuporte
            // 
            btnSuporte.Location = new Point(81, 413);
            btnSuporte.Name = "btnSuporte";
            btnSuporte.Size = new Size(457, 71);
            btnSuporte.TabIndex = 3;
            btnSuporte.Text = "SUPORTE";
            btnSuporte.UseVisualStyleBackColor = true;
            // 
            // btnSair
            // 
            btnSair.Location = new Point(81, 490);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(457, 71);
            btnSair.TabIndex = 4;
            btnSair.Text = "SAIR";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(lblPainel);
            panel1.Location = new Point(219, 55);
            panel1.Name = "panel1";
            panel1.Size = new Size(191, 65);
            panel1.TabIndex = 5;
            // 
            // panelNome
            // 
            panelNome.BackColor = SystemColors.Control;
            panelNome.Controls.Add(lblOla);
            panelNome.Location = new Point(81, 144);
            panelNome.Name = "panelNome";
            panelNome.Size = new Size(457, 65);
            panelNome.TabIndex = 6;
            // 
            // lblOla
            // 
            lblOla.AutoSize = true;
            lblOla.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOla.ForeColor = SystemColors.ActiveCaptionText;
            lblOla.Location = new Point(152, 24);
            lblOla.Name = "lblOla";
            lblOla.Size = new Size(159, 21);
            lblOla.TabIndex = 1;
            lblOla.Text = "Texto a ser alterado";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { sistemaToolStripMenuItem, cadastroToolStripMenuItem, ajudaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(624, 24);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // sistemaToolStripMenuItem
            // 
            sistemaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { trocaDeUsuárioToolStripMenuItem, sairDoSistemaToolStripMenuItem });
            sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            sistemaToolStripMenuItem.Size = new Size(60, 20);
            sistemaToolStripMenuItem.Text = "Sistema";
            // 
            // trocaDeUsuárioToolStripMenuItem
            // 
            trocaDeUsuárioToolStripMenuItem.Name = "trocaDeUsuárioToolStripMenuItem";
            trocaDeUsuárioToolStripMenuItem.Size = new Size(162, 22);
            trocaDeUsuárioToolStripMenuItem.Text = "Troca de Usuário";
            trocaDeUsuárioToolStripMenuItem.Click += trocaDeUsuárioToolStripMenuItem_Click;
            // 
            // sairDoSistemaToolStripMenuItem
            // 
            sairDoSistemaToolStripMenuItem.Name = "sairDoSistemaToolStripMenuItem";
            sairDoSistemaToolStripMenuItem.Size = new Size(162, 22);
            sairDoSistemaToolStripMenuItem.Text = "Sair do Sistema";
            sairDoSistemaToolStripMenuItem.Click += sairDoSistemaToolStripMenuItem_Click;
            // 
            // cadastroToolStripMenuItem
            // 
            cadastroToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { equipamentosToolStripMenuItem, clientesToolStripMenuItem });
            cadastroToolStripMenuItem.Name = "cadastroToolStripMenuItem";
            cadastroToolStripMenuItem.Size = new Size(66, 20);
            cadastroToolStripMenuItem.Text = "Cadastro";
            // 
            // equipamentosToolStripMenuItem
            // 
            equipamentosToolStripMenuItem.Name = "equipamentosToolStripMenuItem";
            equipamentosToolStripMenuItem.Size = new Size(180, 22);
            equipamentosToolStripMenuItem.Text = "Equipamentos";
            equipamentosToolStripMenuItem.Click += equipamentosToolStripMenuItem_Click;
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(180, 22);
            clientesToolStripMenuItem.Text = "Clientes";
            clientesToolStripMenuItem.Click += clientesToolStripMenuItem_Click;
            // 
            // ajudaToolStripMenuItem
            // 
            ajudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sobreToolStripMenuItem });
            ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            ajudaToolStripMenuItem.Size = new Size(50, 20);
            ajudaToolStripMenuItem.Text = "Ajuda";
            // 
            // sobreToolStripMenuItem
            // 
            sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            sobreToolStripMenuItem.Size = new Size(104, 22);
            sobreToolStripMenuItem.Text = "Sobre";
            sobreToolStripMenuItem.Click += sobreToolStripMenuItem_Click;
            // 
            // frnMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(624, 573);
            Controls.Add(panelNome);
            Controls.Add(panel1);
            Controls.Add(btnSair);
            Controls.Add(btnSuporte);
            Controls.Add(btnEstoque);
            Controls.Add(btnClientes);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frnMenu";
            Text = "frnMenu";
            FormClosed += frnMenu_FormClosed;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelNome.ResumeLayout(false);
            panelNome.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClientes;
        private Label lblPainel;
        private Button btnEstoque;
        private Button btnSuporte;
        private Button btnSair;
        private Panel panel1;
        private Panel panelNome;
        private Label lblOla;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem sistemaToolStripMenuItem;
        private ToolStripMenuItem trocaDeUsuárioToolStripMenuItem;
        private ToolStripMenuItem sairDoSistemaToolStripMenuItem;
        private ToolStripMenuItem cadastroToolStripMenuItem;
        private ToolStripMenuItem equipamentosToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem ajudaToolStripMenuItem;
        private ToolStripMenuItem sobreToolStripMenuItem;
    }
}