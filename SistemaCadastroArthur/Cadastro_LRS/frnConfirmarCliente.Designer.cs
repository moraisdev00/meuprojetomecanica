namespace Cadastro_LRS
{
    partial class frnConfirmarCliente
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
            panelNome = new Panel();
            lblOla = new Label();
            btnConfirm = new Button();
            btnCancelar = new Button();
            lblCPF = new Label();
            lblDoenca = new Label();
            lblIdade = new Label();
            lblResultNome = new Label();
            lblNome = new Label();
            lblResultIdade = new Label();
            lblResultDoenca = new Label();
            lblResultCpf = new Label();
            lblGenero = new Label();
            lblResultGenero = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            panelNome.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panelNome
            // 
            panelNome.BackColor = SystemColors.Control;
            panelNome.Controls.Add(lblOla);
            panelNome.Location = new Point(262, 39);
            panelNome.Name = "panelNome";
            panelNome.Size = new Size(457, 65);
            panelNome.TabIndex = 10;
            // 
            // lblOla
            // 
            lblOla.AutoSize = true;
            lblOla.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOla.ForeColor = SystemColors.ActiveCaptionText;
            lblOla.Location = new Point(106, 25);
            lblOla.Name = "lblOla";
            lblOla.Size = new Size(242, 21);
            lblOla.TabIndex = 1;
            lblOla.Text = "ConfirmarCadastro de Clientes";
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.Lime;
            btnConfirm.Font = new Font("Segoe UI", 12F);
            btnConfirm.Location = new Point(214, 609);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(278, 66);
            btnConfirm.TabIndex = 13;
            btnConfirm.Text = "Confirmar";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(192, 0, 0);
            btnCancelar.Font = new Font("Segoe UI", 12F);
            btnCancelar.ForeColor = SystemColors.ControlLightLight;
            btnCancelar.Location = new Point(584, 609);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(278, 66);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblCPF
            // 
            lblCPF.AutoSize = true;
            lblCPF.BackColor = SystemColors.Control;
            lblCPF.Font = new Font("Segoe UI", 15F);
            lblCPF.Location = new Point(3, 192);
            lblCPF.Name = "lblCPF";
            lblCPF.Size = new Size(59, 28);
            lblCPF.TabIndex = 4;
            lblCPF.Text = "CPF:  ";
            // 
            // lblDoenca
            // 
            lblDoenca.AutoSize = true;
            lblDoenca.BackColor = SystemColors.Control;
            lblDoenca.Font = new Font("Segoe UI", 15F);
            lblDoenca.Location = new Point(3, 128);
            lblDoenca.Name = "lblDoenca";
            lblDoenca.Size = new Size(88, 28);
            lblDoenca.TabIndex = 3;
            lblDoenca.Text = "Telefone:";
            lblDoenca.Click += lblDoenca_Click;
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.BackColor = SystemColors.Control;
            lblIdade.Font = new Font("Segoe UI", 15F);
            lblIdade.Location = new Point(3, 64);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(189, 28);
            lblIdade.TabIndex = 2;
            lblIdade.Text = "Data de nascimento:";
            lblIdade.Click += lblIdade_Click;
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
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.BackColor = SystemColors.Control;
            lblNome.Font = new Font("Segoe UI", 15F);
            lblNome.Location = new Point(3, 0);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(164, 28);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome do Cliente:";
            // 
            // lblResultIdade
            // 
            lblResultIdade.AutoSize = true;
            lblResultIdade.BackColor = SystemColors.Control;
            lblResultIdade.Font = new Font("Segoe UI", 15F);
            lblResultIdade.Location = new Point(274, 64);
            lblResultIdade.Name = "lblResultIdade";
            lblResultIdade.Size = new Size(131, 28);
            lblResultIdade.TabIndex = 5;
            lblResultIdade.Text = "Texto à inserir";
            // 
            // lblResultDoenca
            // 
            lblResultDoenca.AutoSize = true;
            lblResultDoenca.BackColor = SystemColors.Control;
            lblResultDoenca.Font = new Font("Segoe UI", 15F);
            lblResultDoenca.Location = new Point(274, 128);
            lblResultDoenca.Name = "lblResultDoenca";
            lblResultDoenca.Size = new Size(131, 28);
            lblResultDoenca.TabIndex = 6;
            lblResultDoenca.Text = "Texto à inserir";
            // 
            // lblResultCpf
            // 
            lblResultCpf.AutoSize = true;
            lblResultCpf.BackColor = SystemColors.Control;
            lblResultCpf.Font = new Font("Segoe UI", 15F);
            lblResultCpf.Location = new Point(274, 192);
            lblResultCpf.Name = "lblResultCpf";
            lblResultCpf.Size = new Size(131, 28);
            lblResultCpf.TabIndex = 7;
            lblResultCpf.Text = "Texto à inserir";
            // 
            // lblGenero
            // 
            lblGenero.AutoSize = true;
            lblGenero.BackColor = SystemColors.Control;
            lblGenero.Font = new Font("Segoe UI", 15F);
            lblGenero.Location = new Point(3, 256);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(71, 28);
            lblGenero.TabIndex = 8;
            lblGenero.Text = "E-mail:";
            // 
            // lblResultGenero
            // 
            lblResultGenero.AutoSize = true;
            lblResultGenero.BackColor = SystemColors.Control;
            lblResultGenero.Font = new Font("Segoe UI", 15F);
            lblResultGenero.Location = new Point(274, 256);
            lblResultGenero.Name = "lblResultGenero";
            lblResultGenero.Size = new Size(131, 28);
            lblResultGenero.TabIndex = 9;
            lblResultGenero.Text = "Texto à inserir";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.None;
            tableLayoutPanel1.BackColor = SystemColors.ButtonHighlight;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30.27933F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 69.72067F));
            tableLayoutPanel1.Controls.Add(lblResultGenero, 1, 4);
            tableLayoutPanel1.Controls.Add(lblGenero, 0, 4);
            tableLayoutPanel1.Controls.Add(lblResultCpf, 1, 3);
            tableLayoutPanel1.Controls.Add(lblResultDoenca, 1, 2);
            tableLayoutPanel1.Controls.Add(lblResultIdade, 1, 1);
            tableLayoutPanel1.Controls.Add(lblNome, 0, 0);
            tableLayoutPanel1.Controls.Add(lblResultNome, 1, 0);
            tableLayoutPanel1.Controls.Add(lblIdade, 0, 1);
            tableLayoutPanel1.Controls.Add(lblDoenca, 0, 2);
            tableLayoutPanel1.Controls.Add(lblCPF, 0, 3);
            tableLayoutPanel1.Location = new Point(87, 202);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(895, 344);
            tableLayoutPanel1.TabIndex = 11;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // frnConfirmarCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1081, 778);
            Controls.Add(btnConfirm);
            Controls.Add(btnCancelar);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panelNome);
            Name = "frnConfirmarCliente";
            Text = "frnConfirmarCliente";
            panelNome.ResumeLayout(false);
            panelNome.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelNome;
        private Label lblOla;
        private Button btnConfirm;
        private Button btnCancelar;
        private Label lblCPF;
        private Label lblDoenca;
        private Label lblIdade;
        private Label lblResultNome;
        private Label lblNome;
        private Label lblResultIdade;
        private Label lblResultDoenca;
        private Label lblResultCpf;
        private Label lblGenero;
        private Label lblResultGenero;
        private TableLayoutPanel tableLayoutPanel1;
    }
}