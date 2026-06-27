namespace InfoCollection
{
    partial class Affine_Decryption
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Affine_b = new TextBox();
            Affine_a = new TextBox();
            Cipher = new TextBox();
            click = new Button();
            Text = new TextBox();
            SuspendLayout();
            // 
            // Affine_b
            // 
            Affine_b.Anchor = AnchorStyles.None;
            Affine_b.Location = new Point(690, 196);
            Affine_b.Name = "Affine_b";
            Affine_b.PlaceholderText = "B";
            Affine_b.Size = new Size(62, 29);
            Affine_b.TabIndex = 22;
            // 
            // Affine_a
            // 
            Affine_a.Anchor = AnchorStyles.None;
            Affine_a.Location = new Point(690, 137);
            Affine_a.Name = "Affine_a";
            Affine_a.PlaceholderText = "A";
            Affine_a.Size = new Size(62, 29);
            Affine_a.TabIndex = 21;
            // 
            // Cipher
            // 
            Cipher.Anchor = AnchorStyles.None;
            Cipher.BackColor = SystemColors.ButtonHighlight;
            Cipher.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cipher.Location = new Point(220, 257);
            Cipher.Name = "Cipher";
            Cipher.PlaceholderText = "Cipher";
            Cipher.ReadOnly = true;
            Cipher.Size = new Size(492, 41);
            Cipher.TabIndex = 20;
            // 
            // click
            // 
            click.Anchor = AnchorStyles.None;
            click.BackColor = SystemColors.AppWorkspace;
            click.Location = new Point(338, 335);
            click.Name = "click";
            click.Size = new Size(270, 50);
            click.TabIndex = 19;
            click.Text = "click";
            click.UseVisualStyleBackColor = false;
            click.Click += click_Click;
            // 
            // Text
            // 
            Text.Anchor = AnchorStyles.None;
            Text.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text.Location = new Point(220, 156);
            Text.Name = "Text";
            Text.PlaceholderText = "Text";
            Text.Size = new Size(440, 41);
            Text.TabIndex = 18;
            // 
            // Affine_Decryption
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Affine_b);
            Controls.Add(Affine_a);
            Controls.Add(Cipher);
            Controls.Add(click);
            Controls.Add(Text);
            Name = "Affine_Decryption";
            Size = new Size(950, 550);
            Load += Affine_Decryption_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Affine_b;
        private TextBox Affine_a;
        private TextBox Cipher;
        private Button click;
        private TextBox Text;
    }
}
