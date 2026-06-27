namespace InfoCollection
{
    partial class Caesar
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
            shift = new Button();
            Encrypte = new Button();
            Decrypte = new Button();
            caesar_Encrypte1 = new Caesar_Encrypte();
            caesar_Decrypte1 = new Caesar_Decrypte();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(shift);
            panel1.Controls.Add(Encrypte);
            panel1.Controls.Add(Decrypte);
            panel1.Controls.Add(caesar_Encrypte1);
            panel1.Controls.Add(caesar_Decrypte1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 450);
            panel1.TabIndex = 0;
            // 
            // shift
            // 
            shift.Anchor = AnchorStyles.None;
            shift.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shift.Location = new Point(736, 0);
            shift.Name = "shift";
            shift.Size = new Size(64, 44);
            shift.TabIndex = 1;
            shift.Text = "↩️";
            shift.UseVisualStyleBackColor = true;
            shift.Click += shift_Click;
            // 
            // Encrypte
            // 
            Encrypte.BackColor = SystemColors.AppWorkspace;
            Encrypte.Location = new Point(0, 396);
            Encrypte.Name = "Encrypte";
            Encrypte.Size = new Size(106, 54);
            Encrypte.TabIndex = 2;
            Encrypte.Text = "Encrypte";
            Encrypte.UseVisualStyleBackColor = false;
            Encrypte.Click += Encrypte_Click_1;
            // 
            // Decrypte
            // 
            Decrypte.BackColor = SystemColors.AppWorkspace;
            Decrypte.Location = new Point(0, 335);
            Decrypte.Name = "Decrypte";
            Decrypte.Size = new Size(106, 55);
            Decrypte.TabIndex = 1;
            Decrypte.Text = "Decrypte";
            Decrypte.UseVisualStyleBackColor = false;
            Decrypte.Click += Decrypte_Click;
            // 
            // caesar_Encrypte1
            // 
            caesar_Encrypte1.BackColor = SystemColors.ActiveCaption;
            caesar_Encrypte1.Dock = DockStyle.Fill;
            caesar_Encrypte1.Location = new Point(0, 0);
            caesar_Encrypte1.Name = "caesar_Encrypte1";
            caesar_Encrypte1.Size = new Size(800, 450);
            caesar_Encrypte1.TabIndex = 3;
            // 
            // caesar_Decrypte1
            // 
            caesar_Decrypte1.Dock = DockStyle.Fill;
            caesar_Decrypte1.Location = new Point(0, 0);
            caesar_Decrypte1.Name = "caesar_Decrypte1";
            caesar_Decrypte1.Size = new Size(800, 450);
            caesar_Decrypte1.TabIndex = 4;
            caesar_Decrypte1.Load += caesar_Decrypte1_Load;
            // 
            // Caesar
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Caesar";
            Text = "Caesar";
            WindowState = FormWindowState.Maximized;
            Load += Caesar_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button Decrypte;
        private Button Encrypte;
        private Caesar_Encrypte caesar_Encrypte1;
        private Caesar_Decrypte caesar_Decrypte1;
        private Button shift;
    }
}