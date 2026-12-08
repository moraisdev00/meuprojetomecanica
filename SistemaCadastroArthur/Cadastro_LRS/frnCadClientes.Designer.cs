namespace Cadastro_LRS
{
    partial class frnCadClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frnCadClientes));
            panelNome = new Panel();
            lblOla = new Label();
            txtNomeCliente = new TextBox();
            lblNomeCliente = new Label();
            txtIdade = new TextBox();
            lblIdade = new Label();
            txtDoenca = new TextBox();
            lblDoença = new Label();
            txtCpf = new TextBox();
            lblCpf = new Label();
            lblGenero = new Label();
            radioMasc = new RadioButton();
            radioFem = new RadioButton();
            radioNaoDeclarar = new RadioButton();
            cadUsuario = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            panelNome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelNome
            // 
            panelNome.BackColor = SystemColors.Control;
            panelNome.Controls.Add(lblOla);
            panelNome.Location = new Point(104, 23);
            panelNome.Name = "panelNome";
            panelNome.Size = new Size(457, 65);
            panelNome.TabIndex = 10;
            // 
            // lblOla
            // 
            lblOla.AutoSize = true;
            lblOla.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOla.ForeColor = SystemColors.ActiveCaptionText;
            lblOla.Location = new Point(153, 24);
            lblOla.Name = "lblOla";
            lblOla.Size = new Size(165, 21);
            lblOla.TabIndex = 1;
            lblOla.Text = "Cadastro de Clientes";
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Font = new Font("Segoe UI", 15F);
            txtNomeCliente.Location = new Point(104, 163);
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(457, 34);
            txtNomeCliente.TabIndex = 12;
            // 
            // lblNomeCliente
            // 
            lblNomeCliente.AutoSize = true;
            lblNomeCliente.Font = new Font("Segoe UI", 12F);
            lblNomeCliente.Location = new Point(104, 129);
            lblNomeCliente.Name = "lblNomeCliente";
            lblNomeCliente.Size = new Size(127, 21);
            lblNomeCliente.TabIndex = 11;
            lblNomeCliente.Text = "Nome do Cliente";
            // 
            // txtIdade
            // 
            txtIdade.Font = new Font("Segoe UI", 15F);
            txtIdade.Location = new Point(104, 260);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(457, 34);
            txtIdade.TabIndex = 14;
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.Font = new Font("Segoe UI", 12F);
            lblIdade.Location = new Point(104, 223);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(150, 21);
            lblIdade.TabIndex = 13;
            lblIdade.Text = "Data de Nascimento";
            lblIdade.Click += lblIdade_Click;
            // 
            // txtDoenca
            // 
            txtDoenca.Font = new Font("Segoe UI", 15F);
            txtDoenca.Location = new Point(104, 348);
            txtDoenca.Name = "txtDoenca";
            txtDoenca.Size = new Size(457, 34);
            txtDoenca.TabIndex = 16;
            // 
            // lblDoença
            // 
            lblDoença.AutoSize = true;
            lblDoença.Font = new Font("Segoe UI", 12F);
            lblDoença.Location = new Point(104, 314);
            lblDoença.Name = "lblDoença";
            lblDoença.Size = new Size(67, 21);
            lblDoença.TabIndex = 15;
            lblDoença.Text = "Telefone";
            lblDoença.Click += lblDoença_Click;
            // 
            // txtCpf
            // 
            txtCpf.Font = new Font("Segoe UI", 15F);
            txtCpf.Location = new Point(104, 438);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(457, 34);
            txtCpf.TabIndex = 18;
            txtCpf.TextChanged += txtCpf_TextChanged;
            // 
            // lblCpf
            // 
            lblCpf.AutoSize = true;
            lblCpf.Font = new Font("Segoe UI", 12F);
            lblCpf.Location = new Point(104, 399);
            lblCpf.Name = "lblCpf";
            lblCpf.Size = new Size(54, 21);
            lblCpf.TabIndex = 17;
            lblCpf.Text = "E-mail";
            // 
            // lblGenero
            // 
            lblGenero.AutoSize = true;
            lblGenero.Font = new Font("Segoe UI", 12F);
            lblGenero.Location = new Point(104, 572);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(61, 21);
            lblGenero.TabIndex = 19;
            lblGenero.Text = "Genero";
            // 
            // radioMasc
            // 
            radioMasc.AutoSize = true;
            radioMasc.Location = new Point(104, 605);
            radioMasc.Name = "radioMasc";
            radioMasc.Size = new Size(80, 19);
            radioMasc.TabIndex = 20;
            radioMasc.TabStop = true;
            radioMasc.Text = "Masculino";
            radioMasc.UseVisualStyleBackColor = true;
            // 
            // radioFem
            // 
            radioFem.AutoSize = true;
            radioFem.Location = new Point(201, 605);
            radioFem.Name = "radioFem";
            radioFem.Size = new Size(75, 19);
            radioFem.TabIndex = 21;
            radioFem.TabStop = true;
            radioFem.Text = "Feminino";
            radioFem.UseVisualStyleBackColor = true;
            // 
            // radioNaoDeclarar
            // 
            radioNaoDeclarar.AutoSize = true;
            radioNaoDeclarar.Location = new Point(293, 605);
            radioNaoDeclarar.Name = "radioNaoDeclarar";
            radioNaoDeclarar.Size = new Size(129, 19);
            radioNaoDeclarar.TabIndex = 22;
            radioNaoDeclarar.TabStop = true;
            radioNaoDeclarar.Text = "Prefiro não Declarar";
            radioNaoDeclarar.UseVisualStyleBackColor = true;
            // 
            // cadUsuario
            // 
            cadUsuario.BackColor = Color.FromArgb(128, 255, 128);
            cadUsuario.Location = new Point(104, 664);
            cadUsuario.Name = "cadUsuario";
            cadUsuario.Size = new Size(221, 64);
            cadUsuario.TabIndex = 23;
            cadUsuario.Text = "Cadastrar Usuário";
            cadUsuario.UseVisualStyleBackColor = false;
            cadUsuario.Click += cadUsuario_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 15F);
            textBox1.Location = new Point(104, 526);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(457, 34);
            textBox1.TabIndex = 24;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(104, 488);
            label1.Name = "label1";
            label1.Size = new Size(74, 21);
            label1.TabIndex = 25;
            label1.Text = "Endereço";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.LightCoral;
            button1.Location = new Point(340, 664);
            button1.Name = "button1";
            button1.Size = new Size(221, 64);
            button1.TabIndex = 26;
            button1.Text = "Cancelar Cadastro";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(575, 572);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(116, 86);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 27;
            pictureBox1.TabStop = false;
            // 
            // frnCadClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(703, 765);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(cadUsuario);
            Controls.Add(radioNaoDeclarar);
            Controls.Add(radioFem);
            Controls.Add(radioMasc);
            Controls.Add(lblGenero);
            Controls.Add(txtCpf);
            Controls.Add(lblCpf);
            Controls.Add(txtDoenca);
            Controls.Add(lblDoença);
            Controls.Add(txtIdade);
            Controls.Add(lblIdade);
            Controls.Add(txtNomeCliente);
            Controls.Add(lblNomeCliente);
            Controls.Add(panelNome);
            Name = "frnCadClientes";
            Text = "frnCadClientes";
            panelNome.ResumeLayout(false);
            panelNome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelNome;
        private Label lblOla;
        private TextBox txtNomeCliente;
        private Label lblNomeCliente;
        private TextBox txtIdade;
        private Label lblIdade;
        private TextBox txtDoenca;
        private Label lblDoença;
        private TextBox txtCpf;
        private Label lblCpf;
        private Label lblGenero;
        private RadioButton radioMasc;
        private RadioButton radioFem;
        private RadioButton radioNaoDeclarar;
        private Button cadUsuario;
        private TextBox textBox1;
        private Label label1;
        private Button button1;
        private PictureBox pictureBox1;
    }
}