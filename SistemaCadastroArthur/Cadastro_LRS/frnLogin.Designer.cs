namespace Cadastro_LRS
{
    partial class frnLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCadastrar = new Button();
            lblNome = new Label();
            txtNome = new TextBox();
            lblIdade = new Label();
            txtIdade = new TextBox();
            SuspendLayout();
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.FromArgb(192, 255, 192);
            btnCadastrar.Font = new Font("Segoe UI", 12F);
            btnCadastrar.Location = new Point(417, 519);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(178, 68);
            btnCadastrar.TabIndex = 0;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 12F);
            lblNome.Location = new Point(178, 128);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(49, 21);
            lblNome.TabIndex = 7;
            lblNome.Text = "Login";
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Segoe UI", 15F);
            txtNome.Location = new Point(178, 163);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(620, 34);
            txtNome.TabIndex = 6;
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.Font = new Font("Segoe UI", 12F);
            lblIdade.Location = new Point(178, 233);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(53, 21);
            lblIdade.TabIndex = 9;
            lblIdade.Text = "Senha";
            // 
            // txtIdade
            // 
            txtIdade.Font = new Font("Segoe UI", 15F);
            txtIdade.Location = new Point(178, 268);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(620, 34);
            txtIdade.TabIndex = 8;
            // 
            // frnLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(987, 654);
            Controls.Add(lblIdade);
            Controls.Add(txtIdade);
            Controls.Add(lblNome);
            Controls.Add(txtNome);
            Controls.Add(btnCadastrar);
            Name = "frnLogin";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCadastrar;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblIdade;
        private TextBox txtIdade;
    }
}
