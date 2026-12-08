namespace Cadastro_LRS
{
    partial class frnSobre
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
            panel1 = new Panel();
            lblSobre = new Label();
            lblOla = new Label();
            panelNome = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            panelNome.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(lblSobre);
            panel1.Location = new Point(406, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(191, 65);
            panel1.TabIndex = 6;
            // 
            // lblSobre
            // 
            lblSobre.AutoSize = true;
            lblSobre.Font = new Font("Segoe UI", 15F);
            lblSobre.ForeColor = SystemColors.ActiveCaptionText;
            lblSobre.Location = new Point(62, 20);
            lblSobre.Name = "lblSobre";
            lblSobre.Size = new Size(64, 28);
            lblSobre.TabIndex = 1;
            lblSobre.Text = "Sobre";
            // 
            // lblOla
            // 
            lblOla.AutoSize = true;
            lblOla.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOla.ForeColor = SystemColors.ActiveCaptionText;
            lblOla.Location = new Point(87, 33);
            lblOla.Name = "lblOla";
            lblOla.Size = new Size(304, 21);
            lblOla.TabIndex = 1;
            lblOla.Text = "Sistema criado por Lucas Roberto Silva";
            lblOla.Click += lblOla_Click;
            // 
            // panelNome
            // 
            panelNome.BackColor = SystemColors.Control;
            panelNome.Controls.Add(label3);
            panelNome.Controls.Add(label2);
            panelNome.Controls.Add(label1);
            panelNome.Controls.Add(lblOla);
            panelNome.Location = new Point(247, 172);
            panelNome.Name = "panelNome";
            panelNome.Size = new Size(457, 193);
            panelNome.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(149, 153);
            label3.Name = "label3";
            label3.Size = new Size(291, 21);
            label3.TabIndex = 4;
            label3.Text = "© Todos os direitos Reservados, 2026";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(75, 69);
            label2.Name = "label2";
            label2.Size = new Size(326, 21);
            label2.TabIndex = 3;
            label2.Text = "orientado pelo professor Matheus Nardes";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(149, 45);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 2;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(396, 489);
            button1.Name = "button1";
            button1.Size = new Size(212, 59);
            button1.TabIndex = 8;
            button1.Text = "OK";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // frnSobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1025, 583);
            Controls.Add(button1);
            Controls.Add(panelNome);
            Controls.Add(panel1);
            Name = "frnSobre";
            Text = "frnSobre";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelNome.ResumeLayout(false);
            panelNome.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblSobre;
        private Label lblOla;
        private Panel panelNome;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button button1;
    }
}