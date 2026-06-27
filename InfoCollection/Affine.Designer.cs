namespace InfoCollection
{
    partial class Affine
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
            affine_Decryption1 = new Affine_Decryption();
            affine_Encryption1 = new Affine_Encryption();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(shift);
            panel1.Controls.Add(Encrypte);
            panel1.Controls.Add(Decrypte);
            panel1.Controls.Add(affine_Decryption1);
            panel1.Controls.Add(affine_Encryption1);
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
            shift.TabIndex = 5;
            shift.Text = "↩️";
            shift.UseVisualStyleBackColor = true;
            shift.Click += shift_Click;
            // 
            // Encrypte
            // 
            Encrypte.BackColor = SystemColors.AppWorkspace;
            Encrypte.Location = new Point(0, 399);
            Encrypte.Name = "Encrypte";
            Encrypte.Size = new Size(106, 54);
            Encrypte.TabIndex = 4;
            Encrypte.Text = "Encrypte";
            Encrypte.UseVisualStyleBackColor = false;
            Encrypte.Click += Encrypte_Click;
            // 
            // Decrypte
            // 
            Decrypte.BackColor = SystemColors.AppWorkspace;
            Decrypte.Location = new Point(3, 338);
            Decrypte.Name = "Decrypte";
            Decrypte.Size = new Size(106, 55);
            Decrypte.TabIndex = 3;
            Decrypte.Text = "Decrypte";
            Decrypte.UseVisualStyleBackColor = false;
            Decrypte.Click += Decrypte_Click;
            // 
            // affine_Decryption1
            // 
            affine_Decryption1.Dock = DockStyle.Fill;
            affine_Decryption1.Location = new Point(0, 0);
            affine_Decryption1.Name = "affine_Decryption1";
            affine_Decryption1.Size = new Size(800, 450);
            affine_Decryption1.TabIndex = 7;
            affine_Decryption1.Load += affine_Decryption1_Load;
            // 
            // affine_Encryption1
            // 
            affine_Encryption1.BackColor = SystemColors.ActiveCaption;
            affine_Encryption1.Dock = DockStyle.Fill;
            affine_Encryption1.Location = new Point(0, 0);
            affine_Encryption1.Name = "affine_Encryption1";
            affine_Encryption1.Size = new Size(800, 450);
            affine_Encryption1.TabIndex = 6;
            // 
            // Affine
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Affine";
            Text = "Affine";
            WindowState = FormWindowState.Maximized;
            Load += Affine_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button Decrypte;
        private Button Encrypte;
        private Button shift;
        private Affine_Decryption affine_Decryption1;
        private Affine_Encryption affine_Encryption1;
    }
}