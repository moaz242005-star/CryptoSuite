namespace InfoCollection
{
    partial class Hill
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
            shift = new Button();
            Encrypte = new Button();
            Decrypte = new Button();
            hill_Encryption1 = new Hill_Encryption();
            hill_Decryption11 = new Hill_Decryption1();
            SuspendLayout();
            // 
            // shift
            // 
            shift.Anchor = AnchorStyles.None;
            shift.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shift.Location = new Point(733, 0);
            shift.Name = "shift";
            shift.Size = new Size(64, 44);
            shift.TabIndex = 12;
            shift.Text = "↩️";
            shift.UseVisualStyleBackColor = true;
            shift.Click += shift_Click;
            // 
            // Encrypte
            // 
            Encrypte.BackColor = SystemColors.AppWorkspace;
            Encrypte.Location = new Point(3, 396);
            Encrypte.Name = "Encrypte";
            Encrypte.Size = new Size(106, 54);
            Encrypte.TabIndex = 10;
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
            Decrypte.TabIndex = 11;
            Decrypte.Text = "Decrypte";
            Decrypte.UseVisualStyleBackColor = false;
            Decrypte.Click += Decrypte_Click;
            // 
            // hill_Encryption1
            // 
            hill_Encryption1.BackColor = SystemColors.ActiveCaption;
            hill_Encryption1.Dock = DockStyle.Fill;
            hill_Encryption1.Location = new Point(0, 0);
            hill_Encryption1.Name = "hill_Encryption1";
            hill_Encryption1.Size = new Size(800, 450);
            hill_Encryption1.TabIndex = 13;
            // 
            // hill_Decryption11
            // 
            hill_Decryption11.Dock = DockStyle.Fill;
            hill_Decryption11.Location = new Point(0, 0);
            hill_Decryption11.Name = "hill_Decryption11";
            hill_Decryption11.Size = new Size(800, 450);
            hill_Decryption11.TabIndex = 14;
            // 
            // Hill
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(shift);
            Controls.Add(Encrypte);
            Controls.Add(Decrypte);
            Controls.Add(hill_Decryption11);
            Controls.Add(hill_Encryption1);
            Name = "Hill";
            Text = "Hill";
            WindowState = FormWindowState.Maximized;
            Load += Hill_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button shift;
        private Button Encrypte;
        private Button Decrypte;
        private Hill_Encryption hill_Encryption1;
        private Hill_Decryption1 hill_Decryption11;
    }
}