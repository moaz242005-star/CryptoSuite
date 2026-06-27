namespace InfoCollection
{
    partial class Mono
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
            mono_Encryption1 = new Mono_Encryption();
            mono_Decrypte1 = new Mono_Decrypte();
            SuspendLayout();
            // 
            // shift
            // 
            shift.Anchor = AnchorStyles.None;
            shift.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shift.Location = new Point(733, 0);
            shift.Name = "shift";
            shift.Size = new Size(64, 44);
            shift.TabIndex = 10;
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
            Encrypte.TabIndex = 8;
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
            Decrypte.TabIndex = 9;
            Decrypte.Text = "Decrypte";
            Decrypte.UseVisualStyleBackColor = false;
            Decrypte.Click += Decrypte_Click;
            // 
            // mono_Encryption1
            // 
            mono_Encryption1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            mono_Encryption1.BackColor = SystemColors.ActiveCaption;
            mono_Encryption1.Dock = DockStyle.Fill;
            mono_Encryption1.Location = new Point(0, 0);
            mono_Encryption1.Name = "mono_Encryption1";
            mono_Encryption1.Size = new Size(800, 450);
            mono_Encryption1.TabIndex = 11;
            // 
            // mono_Decrypte1
            // 
            mono_Decrypte1.Dock = DockStyle.Fill;
            mono_Decrypte1.Location = new Point(0, 0);
            mono_Decrypte1.Name = "mono_Decrypte1";
            mono_Decrypte1.Size = new Size(800, 450);
            mono_Decrypte1.TabIndex = 12;
            mono_Decrypte1.Load += mono_Decrypte1_Load;
            // 
            // Mono
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Encrypte);
            Controls.Add(Decrypte);
            Controls.Add(shift);
            Controls.Add(mono_Decrypte1);
            Controls.Add(mono_Encryption1);
            Name = "Mono";
            Text = "Mono";
            WindowState = FormWindowState.Maximized;
            Load += Mono_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button shift;
        private Button Encrypte;
        private Button Decrypte;
        private Mono_Encryption mono_Encryption1;
        private Mono_Decrypte mono_Decrypte1;
    }
}