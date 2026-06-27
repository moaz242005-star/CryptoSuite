namespace InfoCollection
{
    partial class Playfair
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
            Decrypte = new Button();
            Encrypte = new Button();
            shift = new Button();
            panel1 = new Panel();
            playfair_Encrypte2 = new Playfair_Encrypte();
            playfair_Decrypte1 = new Playfair_Decrypte();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Decrypte
            // 
            Decrypte.BackColor = SystemColors.AppWorkspace;
            Decrypte.Location = new Point(3, 332);
            Decrypte.Name = "Decrypte";
            Decrypte.Size = new Size(106, 55);
            Decrypte.TabIndex = 2;
            Decrypte.Text = "Decrypte";
            Decrypte.UseVisualStyleBackColor = false;
            Decrypte.Click += Decrypte_Click;
            // 
            // Encrypte
            // 
            Encrypte.BackColor = SystemColors.AppWorkspace;
            Encrypte.Location = new Point(3, 393);
            Encrypte.Name = "Encrypte";
            Encrypte.Size = new Size(106, 54);
            Encrypte.TabIndex = 3;
            Encrypte.Text = "Encrypte";
            Encrypte.UseVisualStyleBackColor = false;
            Encrypte.Click += Encrypte_Click;
            // 
            // shift
            // 
            shift.Anchor = AnchorStyles.None;
            shift.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shift.Location = new Point(736, 3);
            shift.Name = "shift";
            shift.Size = new Size(64, 44);
            shift.TabIndex = 4;
            shift.Text = "↩️";
            shift.UseVisualStyleBackColor = true;
            shift.Click += shift_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(shift);
            panel1.Controls.Add(Encrypte);
            panel1.Controls.Add(Decrypte);
            panel1.Controls.Add(playfair_Encrypte2);
            panel1.Controls.Add(playfair_Decrypte1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 450);
            panel1.TabIndex = 5;
            // 
            // playfair_Encrypte2
            // 
            playfair_Encrypte2.BackColor = SystemColors.ActiveCaption;
            playfair_Encrypte2.Dock = DockStyle.Fill;
            playfair_Encrypte2.Location = new Point(0, 0);
            playfair_Encrypte2.Name = "playfair_Encrypte2";
            playfair_Encrypte2.Size = new Size(800, 450);
            playfair_Encrypte2.TabIndex = 7;
            // 
            // playfair_Decrypte1
            // 
            playfair_Decrypte1.Dock = DockStyle.Fill;
            playfair_Decrypte1.Location = new Point(0, 0);
            playfair_Decrypte1.Name = "playfair_Decrypte1";
            playfair_Decrypte1.Size = new Size(800, 450);
            playfair_Decrypte1.TabIndex = 6;
            playfair_Decrypte1.Load += playfair_Decrypte1_Load;
            // 
            // Playfair
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Playfair";
            Text = "Playfair";
            WindowState = FormWindowState.Maximized;
            Load += Playfair_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button Decrypte;
        private Button Encrypte;
        private Button shift;
        private Panel panel1;
        private Playfair_Decrypte playfair_Decrypte1;
        private Playfair_Encrypte playfair_Encrypte2;
    }
}