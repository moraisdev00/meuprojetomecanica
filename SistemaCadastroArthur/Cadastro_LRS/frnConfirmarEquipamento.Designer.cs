namespace Cadastro_LRS
{
    partial class frnConfirmarEquipamento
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
            lblNome = new Label();
            lblResultNome = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblResultFornecedor = new Label();
            lblResultPreco = new Label();
            lblResultQuant = new Label();
            lblQuant = new Label();
            lblPreco = new Label();
            lblFornecedor = new Label();
            btnCancelar = new Button();
            btnConfirm = new Button();
            panelNome = new Panel();
            lblOla = new Label();
            tableLayoutPanel1.SuspendLayout();
            panelNome.SuspendLayout();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.BackColor = SystemColors.Control;
            lblNome.Font = new Font("Segoe UI", 15F);
            lblNome.Location = new Point(3, 0);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(226, 28);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome do Equipamento: ";
            // 
            // lblResultNome
            // 
            lblResultNome.AutoSize = true;
            lblResultNome.BackColor = SystemColors.Control;
            lblResultNome.Font = new Font("Segoe UI", 15F);
            lblResultNome.Location = new Point(274, 0);
            lblResultNome.Name = "lblResultNome";
            lblResultNome.Size = new Size(131, 28);
            lblResultNome.TabIndex = 1;
            lblResultNome.Text = "Texto à inserir";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.None;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30.27933F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 69.72067F));
            tableLayoutPanel1.Controls.Add(lblResultFornecedor, 1, 3);
            tableLayoutPanel1.Controls.Add(lblResultPreco, 1, 2);
            tableLayoutPanel1.Controls.Add(lblResultQuant, 1, 1);
            tableLayoutPanel1.Controls.Add(lblNome, 0, 0);
            tableLayoutPanel1.Controls.Add(lblResultNome, 1, 0);
            tableLayoutPanel1.Controls.Add(lblQuant, 0, 1);
            tableLayoutPanel1.Controls.Add(lblPreco, 0, 2);
            tableLayoutPanel1.Controls.Add(lblFornecedor, 0, 3);
            tableLayoutPanel1.Location = new Point(109, 178);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(895, 272);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // lblResultFornecedor
            // 
            lblResultFornecedor.AutoSize = true;
            lblResultFornecedor.BackColor = SystemColors.Control;
            lblResultFornecedor.Font = new Font("Segoe UI", 15F);
            lblResultFornecedor.Location = new Point(274, 204);
            lblResultFornecedor.Name = "lblResultFornecedor";
            lblResultFornecedor.Size = new Size(131, 28);
            lblResultFornecedor.TabIndex = 7;
            lblResultFornecedor.Text = "Texto à inserir";
            // 
            // lblResultPreco
            // 
            lblResultPreco.AutoSize = true;
            lblResultPreco.BackColor = SystemColors.Control;
            lblResultPreco.Font = new Font("Segoe UI", 15F);
            lblResultPreco.Location = new Point(274, 136);
            lblResultPreco.Name = "lblResultPreco";
            lblResultPreco.Size = new Size(131, 28);
            lblResultPreco.TabIndex = 6;
            lblResultPreco.Text = "Texto à inserir";
            // 
            // lblResultQuant
            // 
            lblResultQuant.AutoSize = true;
            lblResultQuant.BackColor = SystemColors.Control;
            lblResultQuant.Font = new Font("Segoe UI", 15F);
            lblResultQuant.Location = new Point(274, 68);
            lblResultQuant.Name = "lblResultQuant";
            lblResultQuant.Size = new Size(131, 28);
            lblResultQuant.TabIndex = 5;
            lblResultQuant.Text = "Texto à inserir";
            // 
            // lblQuant
            // 
            lblQuant.AutoSize = true;
            lblQuant.BackColor = SystemColors.Control;
            lblQuant.Font = new Font("Segoe UI", 15F);
            lblQuant.Location = new Point(3, 68);
            lblQuant.Name = "lblQuant";
            lblQuant.Size = new Size(124, 28);
            lblQuant.TabIndex = 2;
            lblQuant.Text = "Quantidade: ";
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.BackColor = SystemColors.Control;
            lblPreco.Font = new Font("Segoe UI", 15F);
            lblPreco.Location = new Point(3, 136);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(70, 28);
            lblPreco.TabIndex = 3;
            lblPreco.Text = "Preço: ";
            // 
            // lblFornecedor
            // 
            lblFornecedor.AutoSize = true;
            lblFornecedor.BackColor = SystemColors.Control;
            lblFornecedor.Font = new Font("Segoe UI", 15F);
            lblFornecedor.Location = new Point(3, 204);
            lblFornecedor.Name = "lblFornecedor";
            lblFornecedor.Size = new Size(121, 28);
            lblFornecedor.TabIndex = 4;
            lblFornecedor.Text = "Fornecedor: ";
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(192, 0, 0);
            btnCancelar.Font = new Font("Segoe UI", 12F);
            btnCancelar.ForeColor = SystemColors.ControlLightLight;
            btnCancelar.Location = new Point(562, 519);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(278, 66);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.Lime;
            btnConfirm.Font = new Font("Segoe UI", 12F);
            btnConfirm.Location = new Point(245, 519);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(278, 66);
            btnConfirm.TabIndex = 4;
            btnConfirm.Text = "Confirmar";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // panelNome
            // 
            panelNome.BackColor = SystemColors.Control;
            panelNome.Controls.Add(lblOla);
            panelNome.Location = new Point(325, 51);
            panelNome.Name = "panelNome";
            panelNome.Size = new Size(457, 65);
            panelNome.TabIndex = 10;
            // 
            // lblOla
            // 
            lblOla.AutoSize = true;
            lblOla.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOla.ForeColor = SystemColors.ActiveCaptionText;
            lblOla.Location = new Point(89, 23);
            lblOla.Name = "lblOla";
            lblOla.Size = new Size(295, 21);
            lblOla.TabIndex = 1;
            lblOla.Text = "Confirmar Cadastro de Equipamentos";
            // 
            // frnConfirmarEquipamento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1096, 747);
            Controls.Add(panelNome);
            Controls.Add(btnConfirm);
            Controls.Add(btnCancelar);
            Controls.Add(tableLayoutPanel1);
            Name = "frnConfirmarEquipamento";
            Text = "frnConfirmarEquipamento";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panelNome.ResumeLayout(false);
            panelNome.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblNome;
        private Label lblResultNome;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblQuant;
        private Label lblResultFornecedor;
        private Label lblResultPreco;
        private Label lblResultQuant;
        private Label lblPreco;
        private Label lblFornecedor;
        private Button btnCancelar;
        private Button btnConfirm;
        private Panel panelNome;
        private Label lblOla;
    }
}