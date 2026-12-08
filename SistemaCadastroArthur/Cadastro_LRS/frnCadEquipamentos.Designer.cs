namespace Cadastro_LRS
{
    partial class frnCadEquipamentos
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
            lblOla = new Label();
            panelNome = new Panel();
            txtNome = new TextBox();
            txtQuant = new TextBox();
            lblQuant = new Label();
            txtPreco = new TextBox();
            lblPreco = new Label();
            txtFornecedor = new TextBox();
            lblFornecedor = new Label();
            btnCadEquip = new Button();
            panelNome.SuspendLayout();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 12F);
            lblNome.Location = new Point(69, 168);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(171, 21);
            lblNome.TabIndex = 8;
            lblNome.Text = "Nome do Equipamento";
            // 
            // lblOla
            // 
            lblOla.AutoSize = true;
            lblOla.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOla.ForeColor = SystemColors.ActiveCaptionText;
            lblOla.Location = new Point(130, 24);
            lblOla.Name = "lblOla";
            lblOla.Size = new Size(214, 21);
            lblOla.TabIndex = 1;
            lblOla.Text = "Cadastro de Equipamentos";
            // 
            // panelNome
            // 
            panelNome.BackColor = SystemColors.Control;
            panelNome.Controls.Add(lblOla);
            panelNome.Location = new Point(246, 35);
            panelNome.Name = "panelNome";
            panelNome.Size = new Size(457, 65);
            panelNome.TabIndex = 9;
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Segoe UI", 15F);
            txtNome.Location = new Point(69, 205);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(759, 34);
            txtNome.TabIndex = 10;
            // 
            // txtQuant
            // 
            txtQuant.Font = new Font("Segoe UI", 15F);
            txtQuant.Location = new Point(69, 303);
            txtQuant.Name = "txtQuant";
            txtQuant.Size = new Size(234, 34);
            txtQuant.TabIndex = 12;
            // 
            // lblQuant
            // 
            lblQuant.AutoSize = true;
            lblQuant.Font = new Font("Segoe UI", 12F);
            lblQuant.Location = new Point(69, 268);
            lblQuant.Name = "lblQuant";
            lblQuant.Size = new Size(176, 21);
            lblQuant.TabIndex = 11;
            lblQuant.Text = "Quantidade em Estoque";
            lblQuant.Click += lblQuant_Click;
            // 
            // txtPreco
            // 
            txtPreco.Font = new Font("Segoe UI", 15F);
            txtPreco.Location = new Point(328, 303);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(234, 34);
            txtPreco.TabIndex = 14;
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Font = new Font("Segoe UI", 12F);
            lblPreco.Location = new Point(328, 268);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(190, 21);
            lblPreco.TabIndex = 13;
            lblPreco.Text = "Preço de Compra Unitário";
            // 
            // txtFornecedor
            // 
            txtFornecedor.Font = new Font("Segoe UI", 15F);
            txtFornecedor.Location = new Point(594, 303);
            txtFornecedor.Name = "txtFornecedor";
            txtFornecedor.Size = new Size(234, 34);
            txtFornecedor.TabIndex = 16;
            // 
            // lblFornecedor
            // 
            lblFornecedor.AutoSize = true;
            lblFornecedor.Font = new Font("Segoe UI", 12F);
            lblFornecedor.Location = new Point(594, 268);
            lblFornecedor.Name = "lblFornecedor";
            lblFornecedor.Size = new Size(89, 21);
            lblFornecedor.TabIndex = 15;
            lblFornecedor.Text = "Fornecedor";
            // 
            // btnCadEquip
            // 
            btnCadEquip.BackColor = Color.PaleGreen;
            btnCadEquip.Location = new Point(376, 524);
            btnCadEquip.Name = "btnCadEquip";
            btnCadEquip.Size = new Size(186, 65);
            btnCadEquip.TabIndex = 17;
            btnCadEquip.Text = "Cadastrar Equipamento";
            btnCadEquip.UseVisualStyleBackColor = false;
            btnCadEquip.Click += btnCadEquip_Click;
            // 
            // frnCadEquipamentos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(908, 652);
            Controls.Add(btnCadEquip);
            Controls.Add(txtFornecedor);
            Controls.Add(lblFornecedor);
            Controls.Add(txtPreco);
            Controls.Add(lblPreco);
            Controls.Add(txtQuant);
            Controls.Add(lblQuant);
            Controls.Add(txtNome);
            Controls.Add(panelNome);
            Controls.Add(lblNome);
            Name = "frnCadEquipamentos";
            Text = "frnCadEquipamentos";
            panelNome.ResumeLayout(false);
            panelNome.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private Label lblOla;
        private Panel panelNome;
        private TextBox txtNome;
        private TextBox txtQuant;
        private Label lblQuant;
        private TextBox txtPreco;
        private Label lblPreco;
        private TextBox txtFornecedor;
        private Label lblFornecedor;
        private Button btnCadEquip;
    }
}