namespace InfoCollection
{
    partial class Vigenere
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
            Encrypte = new Button();
            Decrypte = new Button();
            shift = new Button();
            vigenere_Decryption1 = new Vigenere_Decryption();
            vigenere_Encryption1 = new Vigenere_Encryption();
            SuspendLayout();
            // 
            // Encrypte
            // 
            Encrypte.BackColor = SystemColors.AppWorkspace;
            Encrypte.Location = new Point(3, 396);
            Encrypte.Name = "Encrypte";
            Encrypte.Size = new Size(106, 54);
            Encrypte.TabIndex = 5;
            Encrypte.Text = "Encrypte";
            Encrypte.UseVisualStyleBackColor = false;
            Encrypte.Click += Encrypte_Click;
            // 
            // Decrypte
            // 
            Decrypte.BackColor = SystemColors.AppWorkspace;
            Decrypte.Location = new Point(3, 335);
            Decrypte.Name = "Decrypte";
            Decrypte.Size = new Size(106, 55);
            Decrypte.TabIndex = 6;
            Decrypte.Text = "Decrypte";
            Decrypte.UseVisualStyleBackColor = false;
            Decrypte.Click += Decrypte_Click;
            // 
            // shift
            // 
            shift.Anchor = AnchorStyles.None;
            shift.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shift.Location = new Point(733, 0);
            shift.Name = "shift";
            shift.Size = new Size(64, 44);
            shift.TabIndex = 7;
            shift.Text = "↩️";
            shift.UseVisualStyleBackColor = true;
            shift.Click += shift_Click;
            // 
            // vigenere_Decryption1
            // 
            vigenere_Decryption1.BackColor = SystemColors.MenuBar;
            vigenere_Decryption1.Dock = DockStyle.Fill;
            vigenere_Decryption1.Location = new Point(0, 0);
            vigenere_Decryption1.Name = "vigenere_Decryption1";
            vigenere_Decryption1.Size = new Size(800, 450);
            vigenere_Decryption1.TabIndex = 8;
            vigenere_Decryption1.Load += vigenere_Decryption1_Load;
            // 
            // vigenere_Encryption1
            // 
            vigenere_Encryption1.BackColor = SystemColors.ActiveCaption;
            vigenere_Encryption1.Dock = DockStyle.Fill;
            vigenere_Encryption1.Location = new Point(0, 0);
            vigenere_Encryption1.Name = "vigenere_Encryption1";
            vigenere_Encryption1.Size = new Size(800, 450);
            vigenere_Encryption1.TabIndex = 9;
            vigenere_Encryption1.Load += vigenere_Encryption1_Load;
            // 
            // Vigenere
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(shift);
            Controls.Add(Encrypte);
            Controls.Add(Decrypte);
            Controls.Add(vigenere_Encryption1);
            Controls.Add(vigenere_Decryption1);
            Name = "Vigenere";
            Text = "Vigenere";
            WindowState = FormWindowState.Maximized;
            Load += Vigenere_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button Encrypte;
        private Button Decrypte;
        private Button shift;
        private Vigenere_Decryption vigenere_Decryption1;
        private Vigenere_Encryption vigenere_Encryption1;
    }
}