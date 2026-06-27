namespace InfoCollection
{
    partial class Collection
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
            Caesar = new Button();
            Playfair = new Button();
            Affine = new Button();
            Vigenere = new Button();
            Mono = new Button();
            Hill = new Button();
            Autokey = new Button();
            Taijitu = new Button();
            SuspendLayout();
            // 
            // Caesar
            // 
            Caesar.Anchor = AnchorStyles.None;
            Caesar.Location = new Point(93, 60);
            Caesar.Name = "Caesar";
            Caesar.Size = new Size(241, 136);
            Caesar.TabIndex = 0;
            Caesar.Text = "Caesar";
            Caesar.UseVisualStyleBackColor = true;
            Caesar.Click += Caesar_Click;
            // 
            // Playfair
            // 
            Playfair.Anchor = AnchorStyles.None;
            Playfair.Location = new Point(388, 60);
            Playfair.Name = "Playfair";
            Playfair.Size = new Size(241, 136);
            Playfair.TabIndex = 1;
            Playfair.Text = "Playfair";
            Playfair.UseVisualStyleBackColor = true;
            Playfair.Click += Playfair_Click;
            // 
            // Affine
            // 
            Affine.Anchor = AnchorStyles.None;
            Affine.Location = new Point(683, 60);
            Affine.Name = "Affine";
            Affine.Size = new Size(241, 136);
            Affine.TabIndex = 2;
            Affine.Text = "Affine";
            Affine.UseVisualStyleBackColor = true;
            Affine.Click += Affine_Click;
            // 
            // Vigenere
            // 
            Vigenere.Anchor = AnchorStyles.None;
            Vigenere.Location = new Point(93, 248);
            Vigenere.Name = "Vigenere";
            Vigenere.Size = new Size(241, 136);
            Vigenere.TabIndex = 3;
            Vigenere.Text = "Polo_Alphabetic";
            Vigenere.UseVisualStyleBackColor = true;
            Vigenere.Click += Vigenere_Click;
            // 
            // Mono
            // 
            Mono.Anchor = AnchorStyles.None;
            Mono.Location = new Point(388, 248);
            Mono.Name = "Mono";
            Mono.Size = new Size(241, 136);
            Mono.TabIndex = 4;
            Mono.Text = "Mono-Alphabetic";
            Mono.UseVisualStyleBackColor = true;
            Mono.Click += Mono_Click;
            // 
            // Hill
            // 
            Hill.Anchor = AnchorStyles.None;
            Hill.Location = new Point(683, 248);
            Hill.Name = "Hill";
            Hill.Size = new Size(241, 136);
            Hill.TabIndex = 5;
            Hill.Text = "HILL";
            Hill.UseVisualStyleBackColor = true;
            Hill.Click += Hill_Click;
            // 
            // Autokey
            // 
            Autokey.Anchor = AnchorStyles.None;
            Autokey.Location = new Point(93, 439);
            Autokey.Name = "Autokey";
            Autokey.Size = new Size(241, 136);
            Autokey.TabIndex = 6;
            Autokey.Text = "Autokey";
            Autokey.UseVisualStyleBackColor = true;
            Autokey.Click += button1_Click;
            // 
            // Taijitu
            // 
            Taijitu.Anchor = AnchorStyles.None;
            Taijitu.Location = new Point(388, 439);
            Taijitu.Name = "Taijitu";
            Taijitu.Size = new Size(241, 136);
            Taijitu.TabIndex = 7;
            Taijitu.Text = "Taijitu";
            Taijitu.UseVisualStyleBackColor = true;
            Taijitu.Click += Hill_Click_1;
            // 
            // Collection
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(918, 465);
            Controls.Add(Taijitu);
            Controls.Add(Autokey);
            Controls.Add(Hill);
            Controls.Add(Mono);
            Controls.Add(Vigenere);
            Controls.Add(Affine);
            Controls.Add(Playfair);
            Controls.Add(Caesar);
            Name = "Collection";
            Text = "Collection";
            WindowState = FormWindowState.Maximized;
            Load += Collection_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button Caesar;
        private Button Playfair;
        private Button Affine;
        private Button Vigenere;
        private Button Mono;
        private Button Hill;
        private Button Autokey;
        private Button Taijitu;
    }
}